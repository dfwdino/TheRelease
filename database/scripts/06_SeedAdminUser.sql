-- =============================================================================
-- 06_SeedAdminUser.sql
-- Creates the initial admin account in AppReleaseSettings.AdminUsers.
-- Run after 05_SeedLookupData.sql.
--
-- IMPORTANT: Do NOT use this script with a real password in source control.
-- This script is a template. Before running in any environment:
--   1. Generate a secure random salt (16 bytes, Base64 encoded).
--   2. Derive the password hash using PBKDF2-SHA256, 600,000 iterations,
--      32-byte output, Base64 encoded.
--   3. Replace the placeholder values below with your actual values.
--
-- A PowerShell helper to generate these values will be provided in
-- /tools/GenerateAdminHash.ps1 (added in a later build step).
-- =============================================================================

USE Releases;
GO

-- Replace these placeholder values before running.
-- Never commit real credentials to source control.
DECLARE @Email        NVARCHAR(256) = 'admin@example.com';   -- change this
DECLARE @PasswordHash NVARCHAR(MAX) = 'REPLACE_WITH_PBKDF2_HASH';
DECLARE @Salt         NVARCHAR(MAX) = 'REPLACE_WITH_BASE64_SALT';

IF NOT EXISTS (SELECT 1 FROM AppReleaseSettings.AdminUsers WHERE Email = @Email)
BEGIN
    INSERT INTO AppReleaseSettings.AdminUsers (Email, PasswordHash, Salt)
    VALUES (@Email, @PasswordHash, @Salt);
    PRINT 'Admin user created: ' + @Email;
END
ELSE
BEGIN
    PRINT 'Admin user already exists: ' + @Email;
END
GO
