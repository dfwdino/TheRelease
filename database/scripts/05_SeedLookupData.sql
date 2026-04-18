-- =============================================================================
-- 05_SeedLookupData.sql
-- Seeds all AppReleaseSettings lookup tables with default values.
-- Run after 04_CreateLookupTables.sql.
-- Safe to run multiple times -- inserts only rows that do not already exist by Name.
-- =============================================================================

USE Releases;
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.SexualOrientations
-- Used in partner profile and optionally in the user's own profile.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.SexualOrientations (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Straight',                10),
    ('Gay',                     20),
    ('Lesbian',                 30),
    ('Bisexual',                40),
    ('Pansexual',               50),
    ('Asexual',                 60),
    ('Demisexual',              70),
    ('Graysexual',              80),
    ('Queer',                   90),
    ('Questioning',            100),
    ('Fluid',                  110),
    ('Aromantic',              120),
    ('Prefer not to say',      130)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.SexualOrientations WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.PartnerSex
-- Used in the partner profile sex dropdown.
-- Kept as a managed lookup so new options can be added by admin without
-- a code change or deployment.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.PartnerSex (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Male',                    10),
    ('Female',                  20),
    ('Non-binary',              30),
    ('Transgender Male',        40),
    ('Transgender Female',      50),
    ('Genderfluid',             60),
    ('Genderqueer',             70),
    ('Agender',                 80),
    ('Intersex',                90),
    ('Other',                  100),
    ('Prefer not to say',      110)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.PartnerSex WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.Roles
-- The user's role during an activity. Stored in the activity blob.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.Roles (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Top',                     10),
    ('Bottom',                  20),
    ('Switch',                  30),
    ('Dominant',                40),
    ('Submissive',              50),
    ('Verse',                   60),
    ('Giver',                   70),
    ('Receiver',                80),
    ('Other',                   90)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.Roles WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.Positions
-- Physical positions during an activity. Stored in the activity blob.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.Positions (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Missionary',              10),
    ('Doggy Style',             20),
    ('Cowgirl',                 30),
    ('Reverse Cowgirl',         40),
    ('Spooning',                50),
    ('Standing',                60),
    ('Prone Bone',              70),
    ('Lotus',                   80),
    ('Scissors',                90),
    ('Reverse Missionary',     100),
    ('Seated',                 110),
    ('Kneeling',               120),
    ('Side-lying',             130),
    ('Other',                  140)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.Positions WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.ActivityTypes
-- The type of sexual activity. Multiple can be selected per event.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.ActivityTypes (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Vaginal',                 10),
    ('Anal',                    20),
    ('Oral',                    30),
    ('Manual',                  40),
    ('Mutual Masturbation',     50),
    ('Toy Use',                 60),
    ('BDSM',                    70),
    ('Fisting',                 80),
    ('Rimming',                 90),
    ('Dry Humping',            100),
    ('Sensual Massage',        110),
    ('Roleplay',               120),
    ('Other',                  130)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.ActivityTypes WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.ProtectionTypes
-- Protection methods used during an event.
-- None and Other follow mutual-exclusivity rules enforced by the client UI.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.ProtectionTypes (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Male Condom',             10),
    ('Female Condom',           20),
    ('Dental Dam',              30),
    ('Latex Gloves',            40),
    ('PrEP',                    50),
    ('PEP',                     60),
    ('Birth Control Pill',      70),
    ('Birth Control Shot',      80),
    ('Birth Control Implant',   90),
    ('IUD',                    100),
    ('Patch',                  110),
    ('Ring',                   120),
    ('Vasectomy',              130),
    ('Tubal Ligation',         140),
    ('None',                   150),
    ('Other',                  160)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.ProtectionTypes WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.STDTypes
-- Each type appears as a row on the STD test visit entry screen.
-- All default to "Not Tested" when a new test visit is created.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.STDTypes (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('HIV',                     10),
    ('HPV',                     20),
    ('Chlamydia',               30),
    ('Gonorrhea',               40),
    ('Syphilis',                50),
    ('Herpes (HSV-1)',          60),
    ('Herpes (HSV-2)',          70),
    ('Hepatitis A',             80),
    ('Hepatitis B',             90),
    ('Hepatitis C',            100),
    ('Trichomoniasis',         110),
    ('Pubic Lice',             120),
    ('Scabies',                130),
    ('Mycoplasma Genitalium',  140),
    ('Bacterial Vaginosis',    150),
    ('Molluscum Contagiosum',  160)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.STDTypes WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.TimesOfDay
-- The time of day when an activity took place. Stored in the activity blob.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.TimesOfDay (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Morning',                 10),
    ('Afternoon',               20),
    ('Evening',                 30),
    ('Night',                   40)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.TimesOfDay WHERE Name = v.Name
);
GO

-- ---------------------------------------------------------------------------
-- AppReleaseSettings.Climax
-- Climax types during an activity. Multiple can be selected per event.
-- ---------------------------------------------------------------------------
INSERT INTO AppReleaseSettings.Climax (Name, IsActive, DisplayOrder)
SELECT v.Name, 1, v.DisplayOrder
FROM (VALUES
    ('Cum',                     10),
    ('Orgasm',                  20)
) AS v(Name, DisplayOrder)
WHERE NOT EXISTS (
    SELECT 1 FROM AppReleaseSettings.Climax WHERE Name = v.Name
);
GO
