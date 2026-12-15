using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;

namespace KhoHang.Server;

public sealed class ClientSession : IDisposable
{
    public string ConnectionId { get; } = Guid.NewGuid().ToString("N");
    public string BranchId { get; set; } = "UNKNOWN";
    public TcpClient TcpClient { get; }
    public NetworkStream Stream { get; }
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    public ClientSession(TcpClient tcpClient)
    {
        TcpClient = tcpClient;
        Stream = tcpClient.GetStream();
    }

    public async Task SendAsync(NetMessage msg, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(msg);
        await _writeLock.WaitAsync(ct);
        try
        {
            await TcpPacketFraming.SendFrameAsync(Stream, json, ct);
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public void Dispose()
    {
        _writeLock.Dispose();
        Stream.Dispose();
        TcpClient.Dispose();
    }
}

public static class Program
{
    private static readonly ConcurrentDictionary<string, ClientSession> OnlineClients = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public static async Task Main(string[] args)
    {
        // Cập nhật chuỗi kết nối phù hợp với máy chủ SQL Server của nhóm
        const string connectionString =
            "Server=localhost;Database=InventorySyncDB;Trusted_Connection=True;TrustServerCertificate=True;";
        const int port = 9000;

        var db = new DatabaseService(connectionString);
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();

        Console.WriteLine($"[KhoHang.Server] Đang lắng nghe tại cổng {port}...");

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
            listener.Stop();
        };

        try
        {
            while (!cts.Token.IsCancellationRequested)
            {
                var tcpClient = await listener.AcceptTcpClientAsync(cts.Token);
                tcpClient.NoDelay = true;

                var session = new ClientSession(tcpClient);
                OnlineClients.TryAdd(session.ConnectionId, session);

                _ = Task.Run(() => HandleClientAsync(session, db, cts.Token), cts.Token);
            }
        }
        catch (OperationCanceledException) { }
        catch (SocketException ex) when (cts.Token.IsCancellationRequested)
        {
            Console.WriteLine($"[Server] Đã dừng: {ex.Message}");
        }
    }

    private static async Task HandleClientAsync(ClientSession session, DatabaseService db, CancellationToken ct)
    {
        var remote = session.TcpClient.Client.RemoteEndPoint?.ToString() ?? "unknown";
        Console.WriteLine($"[+] Kết nối mới: {remote} (ConnId={session.ConnectionId}) | Online={OnlineClients.Count}");

        try
        {
            while (!ct.IsCancellationRequested && session.TcpClient.Connected)
            {
                string? json = await TcpPacketFraming.ReceiveFrameAsync(session.Stream, ct);
                if (json is null) break;

                NetMessage? msg;
                try
                {
                    msg = JsonSerializer.Deserialize<NetMessage>(json, JsonOptions);
                }
                catch (JsonException)
                {
                    continue;
                }

                if (msg is null) continue;
                if (!string.IsNullOrWhiteSpace(msg.ClientId))
                {
                    session.BranchId = msg.ClientId;
                }

                await DispatchAsync(session, msg, db, ct);
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or OperationCanceledException or EndOfStreamException)
        {
            Console.WriteLine($"[-] Mất kết nối {session.BranchId} ({remote}): {ex.Message}");
        }
        finally
        {
            OnlineClients.TryRemove(session.ConnectionId, out _);
            session.Dispose();
            Console.WriteLine($"[-] Đã dọn dẹp {session.BranchId} | Còn online: {OnlineClients.Count}");
        }
    }

    private static async Task DispatchAsync(
        ClientSession session,
        NetMessage msg,
        DatabaseService db,
        CancellationToken ct)
    {
        switch (msg.Type)
        {
            case "PING":
                await session.SendAsync(new NetMessage { Type = "PONG" }, ct);
                break;

            case "FULL_SYNC_REQ":
            {
                var snapshot = await db.GetFullSnapshotAsync(ct);
                await session.SendAsync(new NetMessage
                {
                    Type = "FULL_SYNC_RES",
                    DataJson = JsonSerializer.Serialize(snapshot.Products)
                }, ct);
                Console.WriteLine($"[FULL_SYNC] Đã gửi {snapshot.Products.Count} mặt hàng cho {session.BranchId}");
                break;
            }

            case "SYNC_EVENT":
            {
                if (string.IsNullOrEmpty(msg.DataJson)) return;
                var item = JsonSerializer.Deserialize<OutboxItemDto>(msg.DataJson, JsonOptions);
                if (item is null || !Guid.TryParse(item.EventId, out var eventGuid)) return;

                string branchId = string.IsNullOrWhiteSpace(msg.ClientId) ? session.BranchId : msg.ClientId;

                if (item.ActionType == "ADJUST_STOCK")
                {
                    var payload = JsonSerializer.Deserialize<AdjustStockPayload>(item.PayloadJson, JsonOptions);
                    if (payload is null) return;

                    var req = new StockEventPayload
                    {
                        EventId = eventGuid,
                        BranchId = branchId,
                        SKU = item.SKU,
                        TxType = payload.Delta >= 0 ? "IMPORT" : "EXPORT",
                        Delta = payload.Delta,
                        ClientCreatedAt = DateTimeOffset.FromUnixTimeSeconds(item.CreatedAtUnix).UtcDateTime
                    };

                    var result = await db.ApplyStockEventAsync(req, ct);

                    // Trả ACK kèm bản ghi mới nhất cho Client gửi
                    await session.SendAsync(new NetMessage
                    {
                        Type = "ACK",
                        EventId = item.EventId,
                        DataJson = JsonSerializer.Serialize(result.Product)
                    }, ct);

                    // Đẩy BROADCAST_UPDATE cho các máy khác (và cả máy gửi nếu cần đồng bộ lại số tồn mới nhất)
                    if (!result.AlreadyProcessed)
                    {
                        await BroadcastAsync(new NetMessage
                        {
                            Type = "BROADCAST_UPDATE",
                            DataJson = JsonSerializer.Serialize(result.Product)
                        });
                    }
                }
                else if (item.ActionType == "RENAME")
                {
                    var payload = JsonSerializer.Deserialize<RenamePayload>(item.PayloadJson, JsonOptions);
                    if (payload is null) return;

                    var req = new RenameEventPayload
                    {
                        EventId = eventGuid,
                        BranchId = branchId,
                        SKU = item.SKU,
                        NewName = payload.NewName,
                        BaseVersion = item.BaseVersion
                    };

                    var result = await db.RenameProductAsync(req, ct);

                    if (result.Status == "CONFLICT")
                    {
                        await session.SendAsync(new NetMessage
                        {
                            Type = "CONFLICT",
                            EventId = item.EventId,
                            DataJson = JsonSerializer.Serialize(new
                            {
                                result.SKU,
                                result.ServerName,
                                result.ClientName,
                                result.ServerVersion,
                                result.BaseVersion
                            })
                        }, ct);
                    }
                    else
                    {
                        await session.SendAsync(new NetMessage
                        {
                            Type = "ACK",
                            EventId = item.EventId,
                            DataJson = JsonSerializer.Serialize(result.Product)
                        }, ct);

                        if (result.Status == "OK" && result.Product is not null)
                        {
                            await BroadcastAsync(new NetMessage
                            {
                                Type = "BROADCAST_UPDATE",
                                DataJson = JsonSerializer.Serialize(result.Product)
                            });
                        }
                    }
                }
                break;
            }
        }
    }

    private static async Task BroadcastAsync(NetMessage message, string? excludeConnectionId = null)
    {
        var tasks = new List<Task>();

        foreach (var kvp in OnlineClients)
        {
            if (kvp.Key == excludeConnectionId) continue;

            var client = kvp.Value;
            tasks.Add(Task.Run(async () =>
            {
                try
                {
                    await client.SendAsync(message);
                }
                catch
                {
                    // Client vừa rớt mạng sẽ được HandleClientAsync dọn dẹp
                }
            }));
        }

        await Task.WhenAll(tasks);
    }
}