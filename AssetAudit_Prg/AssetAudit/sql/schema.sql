/* ============================================================
   Asset Verification (Audit) module - schema
   Target database: ASSET_DB  (same DB used by PMPLTkt_Mgmt)
   Safe to re-run: each object is guarded with IF NOT EXISTS.
   ============================================================ */

USE ASSET_DB;
GO

/* ---------- 1. Verification cycle / window ----------
   One row per monthly verification round. Admin can override
   the StartDate/EndDate; default window is the 1st-3rd.        */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AssetAuditCycle')
BEGIN
    CREATE TABLE dbo.AssetAuditCycle
    (
        CycleId     INT IDENTITY(1,1) PRIMARY KEY,
        CycleName   NVARCHAR(50)  NOT NULL,           -- e.g. 'JUN-2026'
        MonthNo     INT           NOT NULL,           -- 1-12
        YearNo      INT           NOT NULL,
        StartDate   DATE          NOT NULL,           -- window opens
        EndDate     DATE          NOT NULL,           -- window closes
        IsActive    BIT           NOT NULL DEFAULT(1),
        CreatedBy   NVARCHAR(100) NULL,
        CreatedOn   DATETIME      NOT NULL DEFAULT(GETDATE())
    );

    -- one cycle per month/year
    CREATE UNIQUE INDEX UX_AssetAuditCycle_MonthYear
        ON dbo.AssetAuditCycle (MonthNo, YearNo);
END
GO

/* ---------- 2. Verification log ----------
   One row each time an asset is scanned & acknowledged.        */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AssetAuditLog')
BEGIN
    CREATE TABLE dbo.AssetAuditLog
    (
        AuditId          INT IDENTITY(1,1) PRIMARY KEY,
        CycleId          INT           NOT NULL,
        AssetCode        NVARCHAR(50)  NOT NULL,
        LocCode          NVARCHAR(50)  NULL,            -- asset's location
        Status           NVARCHAR(10)  NOT NULL,        -- 'OK' | 'ISSUE'
        Remark           NVARCHAR(500) NULL,            -- required when ISSUE
        VerifiedByEmp    NVARCHAR(50)  NULL,            -- EmpCode of scanner
        VerifiedByName   NVARCHAR(100) NULL,            -- UserName of scanner
        VerifiedByLoc    NVARCHAR(50)  NULL,            -- scanner's DMS/location
        VerifiedDateTime DATETIME      NOT NULL DEFAULT(GETDATE()),
        ComplaintIssueId INT           NULL,            -- link to ComplaintDetails if a ticket was raised
        CreatedOn        DATETIME      NOT NULL DEFAULT(GETDATE()),

        CONSTRAINT FK_AssetAuditLog_Cycle
            FOREIGN KEY (CycleId) REFERENCES dbo.AssetAuditCycle (CycleId)
    );

    CREATE INDEX IX_AssetAuditLog_Cycle_Asset
        ON dbo.AssetAuditLog (CycleId, AssetCode);

    CREATE INDEX IX_AssetAuditLog_Loc
        ON dbo.AssetAuditLog (LocCode);
END
GO

/* ---------- 3. Seed the current month's cycle (default 1st-3rd) ----------
   Harmless if it already exists.                               */
DECLARE @m INT = MONTH(GETDATE());
DECLARE @y INT = YEAR(GETDATE());
DECLARE @name NVARCHAR(50) =
    UPPER(LEFT(DATENAME(MONTH, GETDATE()), 3)) + '-' + CAST(@y AS NVARCHAR(4));

IF NOT EXISTS (SELECT 1 FROM dbo.AssetAuditCycle WHERE MonthNo = @m AND YearNo = @y)
BEGIN
    INSERT INTO dbo.AssetAuditCycle (CycleName, MonthNo, YearNo, StartDate, EndDate, CreatedBy)
    VALUES
    (
        @name, @m, @y,
        DATEFROMPARTS(@y, @m, 1),   -- 1st
        DATEFROMPARTS(@y, @m, 3),   -- 3rd
        'system-seed'
    );
END
GO
