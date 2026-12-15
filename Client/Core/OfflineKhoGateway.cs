using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;

namespace KhoHang.Client.Core
{
    public class OfflineKhoGateway : IDisposable
    {
        private readonly LocalStorageService _storage;
        private readonly ClientSyncEngine _engine;

        public event Action<bool>? OnNetworkStatusChanged;
        public event Action<int>? OnPendingQueueChanged;
        public event Action? OnInventoryReloadNeeded;
        public event Action<NetMessage>? OnConflictDetected;

        public OfflineKhoGateway(string serverIp, int serverPort, string branchId)
        {
            _storage = new LocalStorageService(branchId);
            _engine = new ClientSyncEngine(serverIp, serverPort, branchId, _storage);

            _engine.OnConnectionStatusChanged += s => OnNetworkStatusChanged?.Invoke(s);
            _engine.OnPendingQueueChanged += c => OnPendingQueueChanged?.Invoke(c);
            _engine.OnLocalDataUpdated += () => OnInventoryReloadNeeded?.Invoke();
            _engine.OnConflictReceived += m => OnConflictDetected?.Invoke(m);
        }

        public void Start() => _engine.Start();

        // Bạn làm Nhập hàng gọi hàm này
        public Task NhapHangAsync(string sku, int soLuong, int currentVersion)
            => LuuGiaoDichTonKhoAsync(sku, +Math.Abs(soLuong), currentVersion);

        // Bạn làm Bán hàng gọi hàm này
        public Task BanHangAsync(string sku, int soLuong, int currentVersion)
            => LuuGiaoDichTonKhoAsync(sku, -Math.Abs(soLuong), currentVersion);

        // Bạn làm Sửa tên hàng gọi hàm này
        public async Task DoiTenHangAsync(string sku, string tenMoi, int currentVersion)
        {
            var item = new OutboxItem
            {
                ActionType = "RENAME",
                SKU = sku,
                PayloadJson = JsonSerializer.Serialize(new { NewName = tenMoi }),
                BaseVersion = currentVersion,
                CreatedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
            await _storage.EnqueueAndUpdateLocalAsync(item, newName: tenMoi);
        }

        private async Task LuuGiaoDichTonKhoAsync(string sku, int delta, int currentVersion)
        {
            var item = new OutboxItem
            {
                ActionType = "ADJUST_STOCK",
                SKU = sku,
                PayloadJson = JsonSerializer.Serialize(new { Delta = delta }),
                BaseVersion = currentVersion,
                CreatedAtUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            };
            await _storage.EnqueueAndUpdateLocalAsync(item, stockDelta: delta);
        }

        public Task<List<LocalProduct>> GetDanhSachHangAsync() => _storage.GetAllProductsAsync();

        public void Dispose() => _engine.Dispose();
    }
}