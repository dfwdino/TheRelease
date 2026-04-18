-- =============================================================================
-- 01_CreateDatabase.sql
-- Run this script once on a fresh SQL Server instance.
-- Creates the Releases database, sets recommended options, and creates schemas.
--
-- Schemas:
--   Releases            -- all user data tables
--   AppReleaseSettings  -- admin account and system lookup tables
-- =============================================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'Releases')
BEGIN
    CREATE DATABASE Releases
        COLLATE SQL_Latin1_General_CP1_CI_AS;
END
GO

ALTER DATABASE Releases SET RECOVERY SIMPLE;  -- Appropriate for app data, not a financial ledger
ALTER DATABASE Releases SET READ_COMMITTED_SNAPSHOT ON;  -- Prevents reader/writer blocking
GO

USE Releases;
GO

-- ---------------------------------------------------------------------------
-- Releases schema: owns all user-facing data tables.
-- Separating user data from system configuration makes permissions cleaner
-- and makes it immediately obvious at the DB level which tables are sensitive.
-- ---------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Releases')
BEGIN
    EXEC('CREATE SCHEMA Releases');
END
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings schema: owns admin account and all system lookup tables.
-- These are application-owned configuration values -- never encrypted,
-- never user-specific.
-- ---------------------------------------------------------------------------
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'AppReleaseSettings')
BEGIN
    EXEC('CREATE SCHEMA AppReleaseSettings');
END
GO
