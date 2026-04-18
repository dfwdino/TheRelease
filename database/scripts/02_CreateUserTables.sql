-- =============================================================================
-- 02_CreateUserTables.sql
-- Creates all user-facing tables under the Releases schema.
-- Run after 01_CreateDatabase.sql.
--
-- Design notes:
--   - INT primary keys for performance on every join and index.
--   - UNIQUEIDENTIFIER for any GUID exposed through the API -- prevents
--     sequential ID enumeration attacks.
--   - No FK constraints on user data tables. This is intentional:
--     FKs would let the server infer relationships between encrypted rows,
--     which would be a partial break of the zero-knowledge model.
--     Referential integrity is enforced at the application layer instead.
--   - All encrypted columns are NVARCHAR(MAX) because the AES-256 ciphertext
--     with Base64 encoding will vary in length.
-- =============================================================================

USE Releases;
GO

-- ---------------------------------------------------------------------------
-- Releases.Users: authentication and session control only.
-- No personal data beyond email (needed for login lookup).
-- ---------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'Releases' AND t.name = 'Users'
)
BEGIN
    CREATE TABLE Releases.Users (
        Id               INT              NOT NULL IDENTITY(1,1),
        UserGuid         UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        Email            NVARCHAR(256)    NOT NULL,
        EncryptedKey2    NVARCHAR(MAX)    NOT NULL,
        Salt             NVARCHAR(MAX)    NOT NULL,

        -- SHA-256(Key1) -- lets server verify identity without ever seeing Key1.
        -- See User.cs AuthVerifier property for full explanation.
        AuthVerifier     NVARCHAR(MAX)    NOT NULL,

        CreatedDate      DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        LastActiveDate   DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate     DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        FailedLoginCount INT              NOT NULL DEFAULT 0,
        LockoutEndTime   DATETIME2        NULL,
        IsLocked         BIT              NOT NULL DEFAULT 0,

        CONSTRAINT PK_Releases_Users    PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Releases_Users_UserGuid UNIQUE (UserGuid),
        CONSTRAINT UQ_Releases_Users_Email    UNIQUE (Email)
    );
END
GO

-- ---------------------------------------------------------------------------
-- Releases.UserProfile: optional encrypted personal data about the user.
-- One row per user, created on first profile save (not at registration).
-- ---------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'Releases' AND t.name = 'UserProfile'
)
BEGIN
    CREATE TABLE Releases.UserProfile (
        Id           INT              NOT NULL IDENTITY(1,1),
        ProfileGuid  UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        UserGuid     UNIQUEIDENTIFIER NOT NULL,
        CreatedDate  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        DataBlob     NVARCHAR(MAX)    NOT NULL,

        CONSTRAINT PK_Releases_UserProfile         PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Releases_UserProfile_Guid    UNIQUE (ProfileGuid),
        CONSTRAINT UQ_Releases_UserProfile_UserGuid UNIQUE (UserGuid)  -- one profile per user
    );
END
GO

-- ---------------------------------------------------------------------------
-- Releases.UserActivity: one row per logged sexual activity event.
-- ---------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'Releases' AND t.name = 'UserActivity'
)
BEGIN
    CREATE TABLE Releases.UserActivity (
        Id           INT              NOT NULL IDENTITY(1,1),
        ActivityGuid UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        UserGuid     UNIQUEIDENTIFIER NOT NULL,
        CreatedDate  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        DataBlob     NVARCHAR(MAX)    NOT NULL,

        CONSTRAINT PK_Releases_UserActivity      PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Releases_UserActivity_Guid UNIQUE (ActivityGuid)
    );

    -- Queries always filter by UserGuid first, so this index is critical.
    CREATE NONCLUSTERED INDEX IX_Releases_UserActivity_UserGuid
        ON Releases.UserActivity (UserGuid)
        INCLUDE (ActivityGuid, CreatedDate, ModifiedDate);
END
GO

-- ---------------------------------------------------------------------------
-- Releases.UserPartners: one row per partner profile.
-- LastUsedDate is stored plaintext so the server can sort partners
-- by recency without decrypting DataBlob.
-- ---------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'Releases' AND t.name = 'UserPartners'
)
BEGIN
    CREATE TABLE Releases.UserPartners (
        Id           INT              NOT NULL IDENTITY(1,1),
        PartnerGuid  UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        UserGuid     UNIQUEIDENTIFIER NOT NULL,
        CreatedDate  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        LastUsedDate DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        DataBlob     NVARCHAR(MAX)    NOT NULL,

        CONSTRAINT PK_Releases_UserPartners      PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Releases_UserPartners_Guid UNIQUE (PartnerGuid)
    );

    CREATE NONCLUSTERED INDEX IX_Releases_UserPartners_UserGuid
        ON Releases.UserPartners (UserGuid)
        INCLUDE (PartnerGuid, LastUsedDate);
END
GO

-- ---------------------------------------------------------------------------
-- Releases.UserPartnerSTDStatus: one row per test visit per partner.
-- Full history is preserved -- no updates, only inserts and hard deletes.
-- ---------------------------------------------------------------------------
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'Releases' AND t.name = 'UserPartnerSTDStatus'
)
BEGIN
    CREATE TABLE Releases.UserPartnerSTDStatus (
        Id           INT              NOT NULL IDENTITY(1,1),
        StatusGuid   UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        PartnerGuid  UNIQUEIDENTIFIER NOT NULL,
        CreatedDate  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        DataBlob     NVARCHAR(MAX)    NOT NULL,

        CONSTRAINT PK_Releases_UserPartnerSTDStatus      PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Releases_UserPartnerSTDStatus_Guid UNIQUE (StatusGuid)
    );

    CREATE NONCLUSTERED INDEX IX_Releases_UserPartnerSTDStatus_PartnerGuid
        ON Releases.UserPartnerSTDStatus (PartnerGuid)
        INCLUDE (StatusGuid, CreatedDate);
END
GO
