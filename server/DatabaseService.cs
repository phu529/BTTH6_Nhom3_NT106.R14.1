using System.Data;
using Microsoft.Data.SqlClient;

namespace KhoHang.Server;

public sealed class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<StockApplyResult> ApplyStockEventAsync(StockEventPayload req, CancellationToken ct = default)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand("dbo.sp_ApplyStockEvent", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add(new SqlParameter("@EventId", SqlDbType.UniqueIdentifier) { Value = req.EventId });
        cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.NVarChar, 50) { Value = req.BranchId });
        cmd.Parameters.Add(new SqlParameter("@SKU", SqlDbType.NVarChar, 50) { Value = req.SKU });
        cmd.Parameters.Add(new SqlParameter("@TxType", SqlDbType.NVarChar, 20) { Value = req.TxType });
        cmd.Parameters.Add(new SqlParameter("@Delta", SqlDbType.Int) { Value = req.Delta });
        cmd.Parameters.Add(new SqlParameter("@ClientCreatedAt", SqlDbType.DateTime2) { Value = req.ClientCreatedAt });

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
        {
            throw new InvalidOperationException($"sp_ApplyStockEvent không trả về dữ liệu cho SKU {req.SKU}.");
        }

        return new StockApplyResult
        {
            AlreadyProcessed = reader.GetBoolean(reader.GetOrdinal("AlreadyProcessed")),
            Product = new ProductDto
            {
                SKU = reader.GetString(reader.GetOrdinal("SKU")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
                Version = reader.GetInt32(reader.GetOrdinal("Version")),
                ServerSeq = reader.GetInt64(reader.GetOrdinal("ServerSeq"))
            }
        };
    }

    public async Task<RenameApplyResult> RenameProductAsync(RenameEventPayload req, CancellationToken ct = default)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = new SqlCommand("dbo.sp_RenameProduct", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add(new SqlParameter("@EventId", SqlDbType.UniqueIdentifier) { Value = req.EventId });
        cmd.Parameters.Add(new SqlParameter("@BranchId", SqlDbType.NVarChar, 50) { Value = req.BranchId });
        cmd.Parameters.Add(new SqlParameter("@SKU", SqlDbType.NVarChar, 50) { Value = req.SKU });
        cmd.Parameters.Add(new SqlParameter("@NewName", SqlDbType.NVarChar, 200) { Value = req.NewName });
        cmd.Parameters.Add(new SqlParameter("@BaseVersion", SqlDbType.Int) { Value = req.BaseVersion });

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
        {
            throw new InvalidOperationException($"sp_RenameProduct không trả về dữ liệu cho SKU {req.SKU}.");
        }

        var status = reader.GetString(reader.GetOrdinal("Status"));
        if (status == "CONFLICT")
        {
            return new RenameApplyResult
            {
                Status = status,
                SKU = reader.GetString(reader.GetOrdinal("SKU")),
                ServerName = reader.GetString(reader.GetOrdinal("ServerName")),
                ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                ServerVersion = reader.GetInt32(reader.GetOrdinal("ServerVersion")),
                BaseVersion = reader.GetInt32(reader.GetOrdinal("BaseVersion"))
            };
        }

        return new RenameApplyResult
        {
            Status = status,
            Product = new ProductDto
            {
                SKU = reader.GetString(reader.GetOrdinal("SKU")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
                Version = reader.GetInt32(reader.GetOrdinal("Version")),
                ServerSeq = reader.GetInt64(reader.GetOrdinal("ServerSeq"))
            }
        };
    }

    // D6: Lấy toàn bộ danh sách sản phẩm + mốc ServerSeq mới nhất cho máy khách mới
    public async Task<FullSyncResponse> GetFullSnapshotAsync(CancellationToken ct = default)
    {
        var result = new FullSyncResponse();

        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);

        const string sql = @"
            SELECT SKU, Name, Stock, Version, ServerSeq
            FROM dbo.Products
            ORDER BY SKU;";

        await using var cmd = new SqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        long maxSeq = 0;
        while (await reader.ReadAsync(ct))
        {
            var seq = reader.GetInt64(reader.GetOrdinal("ServerSeq"));
            if (seq > maxSeq) maxSeq = seq;

            result.Products.Add(new ProductDto
            {
                SKU = reader.GetString(reader.GetOrdinal("SKU")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Stock = reader.GetInt32(reader.GetOrdinal("Stock")),
                Version = reader.GetInt32(reader.GetOrdinal("Version")),
                ServerSeq = seq
            });
        }

        result.SnapshotSeq = maxSeq;
        return result;
    }
}