using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;

namespace KhoHang.Client.Core
{
    public class OutboxItem
    {
        public string EventId { get; set; } = Guid.NewGuid().ToString(); // Mã chống trùng phiếu (D5)
        public string ActionType { get; set; } = string.Empty;           // "ADJUST_STOCK" hoặc "RENAME"
        public string SKU { get; set; } = string.Empty;
        public string PayloadJson { get; set; } = string.Empty;
        public int BaseVersion { get; set; }
        public long CreatedAtUnix { get; set; }
    }

    public class LocalProduct
    {
        public string SKU { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Stock { get; set; }
        public int Version { get; set; }
    }

    public class LocalStorageService
    {
        private readonly string _connectionString;

        public LocalStorageService(string branchId)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, $"kho_{branchId}.db");
            _connectionString = $"Data Source={dbPath};Cache=Shared;";
            InitDatabase();
        }

        private void InitDatabase()
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            // Bật WAL + FULL để tắt ngang bằng Task Manager (D7) không mất dữ liệu
            using (var pragma = conn.CreateCommand())
            {
                pragma.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=FULL;";
                pragma.ExecuteNonQuery();
            }

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS LocalProducts (
                    SKU TEXT PRIMARY KEY,
                    Name TEXT NOT NULL,
                    Stock INTEGER NOT NULL,
                    Version INTEGER NOT NULL
                );
                CREATE TABLE IF NOT EXISTS OutboxQueue (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EventId TEXT NOT NULL UNIQUE,
                    ActionType TEXT NOT NULL,
                    SKU TEXT NOT NULL,
                    PayloadJson TEXT NOT NULL,
                    BaseVersion INTEGER NOT NULL,
                    CreatedAtUnix INTEGER NOT NULL
                );";
            cmd.ExecuteNonQuery();
        }

        // Ghi phiếu vào OutboxQueue trên đĩa + cập nhật tồn kho cục bộ cùng lúc
        public async Task EnqueueAndUpdateLocalAsync(OutboxItem item, int stockDelta = 0, string? newName = null)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var tx = (SqliteTransaction)await conn.BeginTransactionAsync();

            try
            {
                await using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO OutboxQueue (EventId, ActionType, SKU, PayloadJson, BaseVersion, CreatedAtUnix)
                        VALUES ($eid, $type, $sku, $payload, $ver, $ts);";
                    cmd.Parameters.AddWithValue("$eid", item.EventId);
                    cmd.Parameters.AddWithValue("$type", item.ActionType);
                    cmd.Parameters.AddWithValue("$sku", item.SKU);
                    cmd.Parameters.AddWithValue("$payload", item.PayloadJson);
                    cmd.Parameters.AddWithValue("$ver", item.BaseVersion);
                    cmd.Parameters.AddWithValue("$ts", item.CreatedAtUnix);
                    await cmd.ExecuteNonQueryAsync();
                }

                if (stockDelta != 0)
                {
                    await using var upd = conn.CreateCommand();
                    upd.Transaction = tx;
                    upd.CommandText = "UPDATE LocalProducts SET Stock = Stock + $delta WHERE SKU = $sku;";
                    upd.Parameters.AddWithValue("$delta", stockDelta);
                    upd.Parameters.AddWithValue("$sku", item.SKU);
                    await upd.ExecuteNonQueryAsync();
                }

                if (!string.IsNullOrEmpty(newName))
                {
                    await using var upd = conn.CreateCommand();
                    upd.Transaction = tx;
                    upd.CommandText = "UPDATE LocalProducts SET Name = $name WHERE SKU = $sku;";
                    upd.Parameters.AddWithValue("$name", newName);
                    upd.Parameters.AddWithValue("$sku", item.SKU);
                    await upd.ExecuteNonQueryAsync();
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<OutboxItem?> PeekOldestAsync()
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT EventId, ActionType, SKU, PayloadJson, BaseVersion, CreatedAtUnix FROM OutboxQueue ORDER BY Id ASC LIMIT 1;";
            await using var r = await cmd.ExecuteReaderAsync();
            if (!await r.ReadAsync()) return null;

            return new OutboxItem
            {
                EventId = r.GetString(0),
                ActionType = r.GetString(1),
                SKU = r.GetString(2),
                PayloadJson = r.GetString(3),
                BaseVersion = r.GetInt32(4),
                CreatedAtUnix = r.GetInt64(5)
            };
        }

        public async Task RemoveByEventIdAsync(string eventId)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM OutboxQueue WHERE EventId = $eid;";
            cmd.Parameters.AddWithValue("$eid", eventId);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<int> GetPendingCountAsync()
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM OutboxQueue;";
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }

        public async Task UpsertProductAsync(LocalProduct p)
        {
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO LocalProducts (SKU, Name, Stock, Version)
                VALUES ($sku, $name, $stock, $ver)
                ON CONFLICT(SKU) DO UPDATE SET Name = excluded.Name, Stock = excluded.Stock, Version = excluded.Version;";
            cmd.Parameters.AddWithValue("$sku", p.SKU);
            cmd.Parameters.AddWithValue("$name", p.Name);
            cmd.Parameters.AddWithValue("$stock", p.Stock);
            cmd.Parameters.AddWithValue("$ver", p.Version);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task<List<LocalProduct>> GetAllProductsAsync()
        {
            var list = new List<LocalProduct>();
            await using var conn = new SqliteConnection(_connectionString);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT SKU, Name, Stock, Version FROM LocalProducts ORDER BY SKU;";
            await using var r = await cmd.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                list.Add(new LocalProduct
                {
                    SKU = r.GetString(0),
                    Name = r.GetString(1),
                    Stock = r.GetInt32(2),
                    Version = r.GetInt32(3)
                });
            }
            return list;
        }
    }
}