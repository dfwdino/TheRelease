-- =============================================================================
-- 04_CreateLookupTables.sql
-- Creates all system lookup tables under the AppReleaseSettings schema.
-- Run after 03_CreateAdminTable.sql.
--
-- All lookup tables share the exact same schema (Id, Name, IsActive,
-- DisplayOrder, CreatedDate, ModifiedDate). They are application-owned
-- plaintext data -- never encrypted.
--
-- Tables created:
--   AppReleaseSettings.SexualOrientations  -- used in partner profile and user profile
--   AppReleaseSettings.PartnerSex          -- used in partner profile (sex dropdown)
--   AppReleaseSettings.Roles               -- used in activity blob
--   AppReleaseSettings.Positions           -- used in activity blob
--   AppReleaseSettings.ActivityTypes       -- used in activity blob
--   AppReleaseSettings.ProtectionTypes     -- used in activity blob
--   AppReleaseSettings.STDTypes            -- used in STD status blob
--   AppReleaseSettings.TimesOfDay          -- used in activity blob
--   AppReleaseSettings.Climax              -- used in activity blob
-- =============================================================================

USE Releases;
GO

-- Helper macro comment: all lookup tables share this exact column set.
-- Id          INT PK IDENTITY
-- Name        NVARCHAR(256) NOT NULL
-- IsActive    BIT NOT NULL DEFAULT 1
-- DisplayOrder INT NOT NULL DEFAULT 0
-- CreatedDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
-- ModifiedDate DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'SexualOrientations'
)
BEGIN
    CREATE TABLE AppReleaseSettings.SexualOrientations (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_SexualOrientations PRIMARY KEY CLUSTERED (Id)
    );
END
GO

-- PartnerSex is a managed lookup so admin can add options without a code change.
-- Options like "Non-binary" or "Intersex" may need to be added over time.
IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'PartnerSex'
)
BEGIN
    CREATE TABLE AppReleaseSettings.PartnerSex (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_PartnerSex PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'Roles'
)
BEGIN
    CREATE TABLE AppReleaseSettings.Roles (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_Roles PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'Positions'
)
BEGIN
    CREATE TABLE AppReleaseSettings.Positions (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_Positions PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'ActivityTypes'
)
BEGIN
    CREATE TABLE AppReleaseSettings.ActivityTypes (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_ActivityTypes PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'ProtectionTypes'
)
BEGIN
    CREATE TABLE AppReleaseSettings.ProtectionTypes (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_ProtectionTypes PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'STDTypes'
)
BEGIN
    CREATE TABLE AppReleaseSettings.STDTypes (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_STDTypes PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'TimesOfDay'
)
BEGIN
    CREATE TABLE AppReleaseSettings.TimesOfDay (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_TimesOfDay PRIMARY KEY CLUSTERED (Id)
    );
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'Climax'
)
BEGIN
    CREATE TABLE AppReleaseSettings.Climax (
        Id           INT           NOT NULL IDENTITY(1,1),
        Name         NVARCHAR(256) NOT NULL,
        IsActive     BIT           NOT NULL DEFAULT 1,
        DisplayOrder INT           NOT NULL DEFAULT 0,
        CreatedDate  DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT PK_AppReleaseSettings_Climax PRIMARY KEY CLUSTERED (Id)
    );
END
GO
