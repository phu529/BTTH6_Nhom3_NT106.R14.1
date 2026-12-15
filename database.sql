-- ============================================================================
-- CSDL Trung tâm (SQL Server) cho Hệ thống Đồng bộ Tồn kho Đa chi nhánh
-- Hỗ trợ: Offline-First, Idempotency (chống trùng EventId), Delta Stock,
--       Optimistic Concurrency (Version), Conflict Audit & Initial Snapshot
-- ============================================================================

IF DB_ID(N'InventorySyncDB') IS NULL
BEGIN
    CREATE DATABASE InventorySyncDB;
END
GO

USE InventorySyncDB;
GO

-- Sequence toàn cục tăng dần trên Server dùng cho D6 (máy C đồng bộ snapshot + bắt kịp delta)
IF OBJECT_ID(N'dbo.Seq_ServerSync', N'SO') IS NULL
BEGIN
    CREATE SEQUENCE dbo.Seq_ServerSync
        AS BIGINT
        START WITH 1
        INCREMENT BY 1;
END
GO

-- === của mặt =========================================================================
-- 1. Bảng Products: Lưu trạng thái hiện tạihàng & Version chống ghi đè
-- ============================================================================
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        SKU         NVARCHAR(50)   NOT NULL PRIMARY KEY,
        Name        NVARCHAR(200)  NOT NULL,
        Stock       INT            NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0),
        Version     INT            NOT NULL CONSTRAINT DF_Products_Version DEFAULT (1),
        ServerSeq   BIGINT         NOT NULL CONSTRAINT DF_Products_ServerSeq DEFAULT (NEXT VALUE FOR dbo.Seq_ServerSync),
        UpdatedAt   DATETIME2(3)   NOT NULL CONSTRAINT DF_Products_UpdatedAt DEFAULT (SYSUTCDATETIME())
        -- Lưu ý: Không đặt CHECK (Stock >= 0) cứng vì 2 chi nhánh có thể bán đồng thời lúc offline;
        -- việc cảnh báo âm kho (oversell) nên xử lý ở tầng nghiệp vụ/log thay vì làm sập luồng sync.
    );
END
GO

-- ============================================================================
-- 2. Bảng ProcessedEvents: Chống trùng EventId tuyệt đối (Kịch bản D5)
-- ============================================================================
IF OBJECT_ID(N'dbo.ProcessedEvents', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProcessedEvents (
        EventId     UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        BranchId    NVARCHAR(50)     NOT NULL,
        EventType   NVARCHAR(30)     NOT NULL, -- 'STOCK_DELTA', 'RENAME', ...
        SKU         NVARCHAR(50)     NOT NULL,
        ServerSeq   BIGINT           NOT NULL,
        ProcessedAt DATETIME2(3)     NOT NULL CONSTRAINT DF_ProcessedEvents_ProcessedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

-- ============================================================================
-- 3. Bảng Transactions: Lưu toàn bộ phiếu nhập/xuất (Kịch bản D3, D5)
-- ============================================================================
IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Transactions (
        TransactionId   BIGINT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EventId         UNIQUEIDENTIFIER NOT NULL,
        BranchId        NVARCHAR(50)     NOT NULL,
        SKU             NVARCHAR(50)     NOT NULL,
        TxType          NVARCHAR(20)     NOT NULL, -- 'EXPORT' (bán/xuất), 'IMPORT' (nhập)
        Delta           INT              NOT NULL, -- Âm khi xuất, dương khi nhập
        StockAfter      INT              NOT NULL,
        ClientCreatedAt DATETIME2(3)     NOT NULL,
        ServerSyncedAt  DATETIME2(3)     NOT NULL CONSTRAINT DF_Transactions_ServerSyncedAt DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT UQ_Transactions_EventId UNIQUE (EventId),
        CONSTRAINT FK_Transactions_Products FOREIGN KEY (SKU) REFERENCES dbo.Products(SKU),
        CONSTRAINT FK_Transactions_ProcessedEvents FOREIGN KEY (EventId) REFERENCES dbo.ProcessedEvents(EventId)
    );

    CREATE INDEX IX_Transactions_SKU_SyncedAt ON dbo.Transactions (SKU, ServerSyncedAt DESC);
END
GO

-- ============================================================================
-- 4. Bảng ConflictLogs: Ghi vết xung đột thuộc tính (Kịch bản D4)
-- ============================================================================
IF OBJECT_ID(N'dbo.ConflictLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ConflictLogs (
        ConflictId      BIGINT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EventId         UNIQUEIDENTIFIER NOT NULL,
        BranchId        NVARCHAR(50)     NOT NULL,
        SKU             NVARCHAR(50)     NOT NULL,
        FieldName       NVARCHAR(50)     NOT NULL, -- Vd: 'Name'
        ClientValue     NVARCHAR(200)    NOT NULL,
        ServerValue     NVARCHAR(200)    NOT NULL,
        BaseVersion     INT              NOT NULL,
        ServerVersion   INT              NOT NULL,
        Resolution      NVARCHAR(50)     NOT NULL, -- 'PENDING_USER', 'KEEP_SERVER', 'KEEP_CLIENT', 'MERGED'
        ResolvedBy      NVARCHAR(100)    NULL,
        DetectedAt      DATETIME2(3)     NOT NULL CONSTRAINT DF_ConflictLogs_DetectedAt DEFAULT (SYSUTCDATETIME())
    );
END
GO

-- ============================================================================
-- 5. Stored Procedure xử lý biến động tồn kho (Idempotent + Atomic cho D3, D5)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_ApplyStockEvent
    @EventId         UNIQUEIDENTIFIER,
    @BranchId        NVARCHAR(50),
    @SKU             NVARCHAR(50),
    @TxType          NVARCHAR(20),
    @Delta           INT,
    @ClientCreatedAt DATETIME2(3)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    -- 1. Kiểm tra trùng EventId (có khóa để tránh race condition khi gửi song song)
    IF EXISTS (SELECT 1 FROM dbo.ProcessedEvents WITH (UPDLOCK, HOLDLOCK) WHERE EventId = @EventId)
    BEGIN
        -- Đã xử lý trước đó -> Trả về trạng thái hiện tại để Client nhận ACK và xóa hàng chờ
        SELECT
            CAST(1 AS BIT) AS AlreadyProcessed,
            SKU,
            Name,
            Stock,
            Version,
            ServerSeq
        FROM dbo.Products
        WHERE SKU = @SKU;

        COMMIT TRANSACTION;
        RETURN;
    END

    -- 2. Khóa dòng sản phẩm và cộng dồn Delta
    DECLARE @NewStock INT;
    DECLARE @NewSeq BIGINT = NEXT VALUE FOR dbo.Seq_ServerSync;

    UPDATE dbo.Products WITH (UPDLOCK, ROWLOCK)
    SET
        Stock     = Stock + @Delta,
        ServerSeq = @NewSeq,
        UpdatedAt = SYSUTCDATETIME()
    WHERE SKU = @SKU;

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Không tìm thấy SKU sản phẩm.', 1;
    END

    SELECT @NewStock = Stock FROM dbo.Products WHERE SKU = @SKU;

    -- 3. Ghi nhận EventId đã xử lý
    INSERT INTO dbo.ProcessedEvents (EventId, BranchId, EventType, SKU, ServerSeq)
    VALUES (@EventId, @BranchId, N'STOCK_DELTA', @SKU, @NewSeq);

    -- 4. Lưu phiếu vào bảng Transactions
    INSERT INTO dbo.Transactions (EventId, BranchId, SKU, TxType, Delta, StockAfter, ClientCreatedAt)
    VALUES (@EventId, @BranchId, @SKU, @TxType, @Delta, @NewStock, @ClientCreatedAt);

    -- 5. Trả kết quả mới nhất để Server broadcast cho các máy khác (D1)
    SELECT
        CAST(0 AS BIT) AS AlreadyProcessed,
        SKU,
        Name,
        Stock,
        Version,
        ServerSeq
    FROM dbo.Products
    WHERE SKU = @SKU;

    COMMIT TRANSACTION;
END
GO

-- ============================================================================
-- 6. Stored Procedure đổi tên sản phẩm (Phát hiện xung đột Version cho D4)
-- ============================================================================
CREATE OR ALTER PROCEDURE dbo.sp_RenameProduct
    @EventId     UNIQUEIDENTIFIER,
    @BranchId    NVARCHAR(50),
    @SKU         NVARCHAR(50),
    @NewName     NVARCHAR(200),
    @BaseVersion INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.ProcessedEvents WITH (UPDLOCK, HOLDLOCK) WHERE EventId = @EventId)
    BEGIN
        SELECT
            N'OK_DUPLICATE' AS Status,
            SKU, Name, Stock, Version, ServerSeq
        FROM dbo.Products WHERE SKU = @SKU;

        COMMIT TRANSACTION;
        RETURN;
    END

    DECLARE @CurrentName NVARCHAR(200);
    DECLARE @CurrentVersion INT;

    SELECT @CurrentName = Name, @CurrentVersion = Version
    FROM dbo.Products WITH (UPDLOCK, ROWLOCK)
    WHERE SKU = @SKU;

    IF @CurrentVersion IS NULL
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 50001, N'Không tìm thấy SKU sản phẩm.', 1;
    END

    -- Kiểm tra xung đột phiên bản (D4)
    IF @BaseVersion <> @CurrentVersion
    BEGIN
        -- Ghi vết xung đột
        INSERT INTO dbo.ConflictLogs (EventId, BranchId, SKU, FieldName, ClientValue, ServerValue, BaseVersion, ServerVersion, Resolution)
        VALUES (@EventId, @BranchId, @SKU, N'Name', @NewName, @CurrentName, @BaseVersion, @CurrentVersion, N'PENDING_USER');

        -- Đánh dấu EventId này đã kiểm tra để không kẹt hàng chờ, trả về thông tin xung đột cho Client bật hộp thoại
        DECLARE @ConflictSeq BIGINT = NEXT VALUE FOR dbo.Seq_ServerSync;
        INSERT INTO dbo.ProcessedEvents (EventId, BranchId, EventType, SKU, ServerSeq)
        VALUES (@EventId, @BranchId, N'RENAME_CONFLICT', @SKU, @ConflictSeq);

        SELECT
            N'CONFLICT' AS Status,
            @SKU AS SKU,
            @CurrentName AS ServerName,
            @NewName AS ClientName,
            @CurrentVersion AS ServerVersion,
            @BaseVersion AS BaseVersion;

        COMMIT TRANSACTION;
        RETURN;
    END

    -- Không xung đột -> Cập nhật tên và tăng Version
    DECLARE @NewSeq BIGINT = NEXT VALUE FOR dbo.Seq_ServerSync;

    UPDATE dbo.Products
    SET
        Name      = @NewName,
        Version   = Version + 1,
        ServerSeq = @NewSeq,
        UpdatedAt = SYSUTCDATETIME()
    WHERE SKU = @SKU;

    INSERT INTO dbo.ProcessedEvents (EventId, BranchId, EventType, SKU, ServerSeq)
    VALUES (@EventId, @BranchId, N'RENAME', @SKU, @NewSeq);

    SELECT
        N'OK' AS Status,
        SKU, Name, Stock, Version, ServerSeq
    FROM dbo.Products WHERE SKU = @SKU;

    COMMIT TRANSACTION;
END
GO

-- ============================================================================
-- 7. Dữ liệu mẫu phục vụ kịch bản Demo D1 - D7
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE SKU = N'SKU-100')
BEGIN
    INSERT INTO dbo.Products (SKU, Name, Stock, Version)
    VALUES
        (N'SKU-100', N'But bi', 50, 1),
        (N'SKU-101', N'Vo 200 trang', 100, 1),
        (N'SKU-102', N'Thuoc ke 20cm', 75, 1);
END
GO