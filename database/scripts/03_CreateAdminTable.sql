-- =============================================================================
-- 03_CreateAdminTable.sql
-- Creates the AdminUsers table under the AppReleaseSettings schema.
-- Run after 02_CreateUserTables.sql.
--
-- Admin accounts are created directly in the database -- there is no
-- registration page. See 06_SeedAdminUser.sql for the initial admin setup.
-- =============================================================================

USE Releases;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.tables t
    JOIN sys.schemas s ON t.schema_id = s.schema_id
    WHERE s.name = 'AppReleaseSettings' AND t.name = 'AdminUsers'
)
BEGIN
    CREATE TABLE AppReleaseSettings.AdminUsers (
        Id           INT              NOT NULL IDENTITY(1,1),
        AdminGuid    UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
        Email        NVARCHAR(256)    NOT NULL,

        -- PBKDF2-SHA256 hash of the admin password.
        -- Unlike user passwords (which derive Key 1 and are never stored),
        -- admin passwords ARE hashed and stored here because admin accounts
        -- have no encryption keys -- they only manage metadata.
        PasswordHash NVARCHAR(MAX)    NOT NULL,
        Salt         NVARCHAR(MAX)    NOT NULL,

        CreatedDate  DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
        ModifiedDate DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),

        CONSTRAINT PK_AppReleaseSettings_AdminUsers      PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_AppReleaseSettings_AdminUsers_Guid  UNIQUE (AdminGuid),
        CONSTRAINT UQ_AppReleaseSettings_AdminUsers_Email UNIQUE (Email)
    );
END
GO
