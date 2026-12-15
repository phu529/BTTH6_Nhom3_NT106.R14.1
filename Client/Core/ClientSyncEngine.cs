using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace KhoHang.Client.Core
{
    public class NetMessage
    {
        public string Type { get; set; } = string.Empty;
        public string? EventId { get; set; }
        public string? ClientId { get; set; }
        public string? DataJson { get; set; }
    }

    public class ClientSyncEngine : IDisposable
    {
        private readonly string _ip;
        private readonly int _port;
        private readonly string _clientId;
        private readonly LocalStorageService _storage;

        private TcpClient? _client;
        private NetworkStream? _stream;
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private readonly CancellationTokenSource _cts = new();
        private readonly ConcurrentDictionary<string, TaskCompletionSource<NetMessage>> _pendingAcks = new();

        private DateTime _lastPongUtc = DateTime.MinValue;
        private bool _isOnline;

        public event Action<bool>? OnConnectionStatusChanged;
        public event Action<int>? OnPendingQueueChanged;
        public event Action? OnLocalDataUpdated;
        public event Action<NetMessage>? OnConflictReceived;

        public ClientSyncEngine(string ip, int port, string clientId, LocalStorageService storage)
        {
            _ip = ip;
            _port = port;
            _clientId = clientId;
            _storage = storage;
        }

        public void Start()
        {
            _ = Task.Run(() => HeartbeatAndConnectLoopAsync(_cts.Token));
            _ = Task.Run(() => OutboxSyncLoopAsync(_cts.Token));
        }

        private void SetOnline(bool online)
        {
            if (_isOnline != online)
            {
                _isOnline = online;
                OnConnectionStatusChanged?.Invoke(_isOnline);
            }
        }

        // Vòng lặp 1: Gửi PING mỗi 1.5s, quá 3.5s không thấy hồi âm -> chuyển Offline ngay (< 5s theo D2)
        private async Task HeartbeatAndConnectLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    if (_client == null || !_client.Connected)
                    {
                        SetOnline(false);
                        CloseSocket();

                        var tcp = new TcpClient();
                        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                        timeoutCts.CancelAfter(TimeSpan.FromSeconds(2));
                        await tcp.ConnectAsync(_ip, _port, timeoutCts.Token);

                        _client = tcp;
                        _stream = tcp.GetStream();
                        _lastPongUtc = DateTime.UtcNow;
                        SetOnline(true);

                        _ = Task.Run(() => ReceiveLoopAsync(_stream, ct), ct);
                        await SendAsync(new NetMessage { Type = "FULL_SYNC_REQ", ClientId = _clientId }, ct);
                    }

                    if ((DateTime.UtcNow - _lastPongUtc).TotalSeconds > 3.5)
                        throw new TimeoutException("Mất kết nối tới Server");

                    await SendAsync(new NetMessage { Type = "PING", ClientId = _clientId }, ct);
                    await Task.Delay(1500, ct);
                }
                catch
                {
                    SetOnline(false);
                    CloseSocket();
                    await Task.Delay(1000, ct);
                }
            }
        }

        // Vòng lặp 2: Nhận dữ liệu từ Server
        private async Task ReceiveLoopAsync(NetworkStream stream, CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    string? json = await TcpPacketFraming.ReceiveFrameAsync(stream, ct);
                    if (json == null) break;

                    _lastPongUtc = DateTime.UtcNow;
                    var msg = JsonSerializer.Deserialize<NetMessage>(json);
                    if (msg == null) continue;

                    switch (msg.Type)
                    {
                        case "PONG":
                            break;

                        case "ACK":
                        case "CONFLICT":
                            if (!string.IsNullOrEmpty(msg.EventId) && _pendingAcks.TryRemove(msg.EventId, out var tcs))
                                tcs.TrySetResult(msg);
                            if (msg.Type == "CONFLICT")
                                OnConflictReceived?.Invoke(msg);
                            break;

                        case "BROADCAST_UPDATE":
                            if (!string.IsNullOrEmpty(msg.DataJson))
                            {
                                var p = JsonSerializer.Deserialize<LocalProduct>(msg.DataJson);
                                if (p != null)
                                {
                                    await _storage.UpsertProductAsync(p);
                                    OnLocalDataUpdated?.Invoke();
                                }
                            }
                            break;

                        case "FULL_SYNC_RES":
                            if (!string.IsNullOrEmpty(msg.DataJson))
                            {
                                var list = JsonSerializer.Deserialize<LocalProduct[]>(msg.DataJson);
                                if (list != null)
                                {
                                    foreach (var p in list) await _storage.UpsertProductAsync(p);
                                    OnLocalDataUpdated?.Invoke();
                                }
                            }
                            break;
                    }
                }
            }
            catch
            {
                SetOnline(false);
                CloseSocket();
            }
        }

        // Vòng lặp 3: Rút từng phiếu từ đĩa gửi lên Server, nhận ACK mới xóa khỏi đĩa (D5, D7)
        private async Task OutboxSyncLoopAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    int count = await _storage.GetPendingCountAsync();
                    OnPendingQueueChanged?.Invoke(count);

                    if (!_isOnline || count == 0)
                    {
                        await Task.Delay(300, ct);
                        continue;
                    }

                    var item = await _storage.PeekOldestAsync();
                    if (item == null) continue;

                    var tcs = new TaskCompletionSource<NetMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                    _pendingAcks[item.EventId] = tcs;

                    await SendAsync(new NetMessage
                    {
                        Type = "SYNC_EVENT",
                        EventId = item.EventId,
                        ClientId = _clientId,
                        DataJson = JsonSerializer.Serialize(item)
                    }, ct);

                    using var ackTimeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
                    ackTimeout.CancelAfter(TimeSpan.FromSeconds(3));

                    var done = await Task.WhenAny(tcs.Task, Task.Delay(Timeout.Infinite, ackTimeout.Token));
                    if (done == tcs.Task)
                    {
                        var reply = await tcs.Task;
                        if (reply.Type == "ACK" || reply.Type == "CONFLICT")
                        {
                            await _storage.RemoveByEventIdAsync(item.EventId);
                            OnPendingQueueChanged?.Invoke(await _storage.GetPendingCountAsync());
                        }
                    }
                    else
                    {
                        _pendingAcks.TryRemove(item.EventId, out _);
                    }
                }
                catch
                {
                    await Task.Delay(500, ct);
                }
            }
        }

        private async Task SendAsync(NetMessage msg, CancellationToken ct)
        {
            if (_stream == null) throw new InvalidOperationException("Offline");
            string json = JsonSerializer.Serialize(msg);
            await _sendLock.WaitAsync(ct);
            try { await TcpPacketFraming.SendFrameAsync(_stream, json, ct); }
            finally { _sendLock.Release(); }
        }

        private void CloseSocket()
        {
            try { _stream?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }
            _stream = null;
            _client = null;
        }

        public void Dispose()
        {
            _cts.Cancel();
            CloseSocket();
            _sendLock.Dispose();
        }
    }
}