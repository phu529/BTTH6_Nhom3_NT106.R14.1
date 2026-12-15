namespace KhoHang.Server;

// Khớp với NetMessage bên ClientSyncEngine.cs
public sealed class NetMessage
{
    public string Type { get; set; } = string.Empty; // PING | FULL_SYNC_REQ | SYNC_EVENT | PONG | FULL_SYNC_RES | ACK | CONFLICT | BROADCAST_UPDATE
    public string? EventId { get; set; }
    public string? ClientId { get; set; }
    public string? DataJson { get; set; }
}

// Khớp với OutboxItem bên LocalStorageService.cs
public sealed class OutboxItemDto
{
    public string EventId { get; set; } = string.Empty;
    public string ActionType { get; set; } = string.Empty; // "ADJUST_STOCK" | "RENAME"
    public string SKU { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public int BaseVersion { get; set; }
    public long CreatedAtUnix { get; set; }
}

public sealed class AdjustStockPayload
{
    public int Delta { get; set; }
}

public sealed class RenamePayload
{
    public string NewName { get; set; } = string.Empty;
}

public sealed class StockEventPayload
{
    public Guid EventId { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string TxType { get; set; } = "EXPORT";
    public int Delta { get; set; }
    public DateTime ClientCreatedAt { get; set; }
}

public sealed class RenameEventPayload
{
    public Guid EventId { get; set; }
    public string BranchId { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string NewName { get; set; } = string.Empty;
    public int BaseVersion { get; set; }
}

public sealed class ProductDto
{
    public string SKU { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int Version { get; set; }
    public long ServerSeq { get; set; }
}

public sealed class StockApplyResult
{
    public bool AlreadyProcessed { get; set; }
    public ProductDto Product { get; set; } = new();
}

public sealed class RenameApplyResult
{
    public string Status { get; set; } = string.Empty; // OK | OK_DUPLICATE | CONFLICT
    public ProductDto? Product { get; set; }
    public string? SKU { get; set; }
    public string? ServerName { get; set; }
    public string? ClientName { get; set; }
    public int ServerVersion { get; set; }
    public int BaseVersion { get; set; }
}

public sealed class FullSyncResponse
{
    public string Type { get; set; } = "FULL_SYNC_RES";
    public long SnapshotSeq { get; set; }
    public List<ProductDto> Products { get; set; } = new();
}