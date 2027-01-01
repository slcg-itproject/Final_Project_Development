/*
===============================================================================
  CG_Dashboard - Remote Database Compatibility & Sync Script (SQL Server 2012+)
  Target Server : 10.200.1.210
  Target DB     : User_DB
  Safe to re-run (idempotent).
===============================================================================
*/
USE [User_DB];
GO

SET NOCOUNT ON;
GO

/* 1. SLCG_Generals_Uploads (Coast Guard Generals & Daily Signals PDFs) */
IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Generals_Uploads (
        UploadID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Category NVARCHAR(50) NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_Category DEFAULT 'Generals',
        DocumentDate DATE NOT NULL,
        Topic NVARCHAR(250) NOT NULL,
        OriginalFileName NVARCHAR(260) NOT NULL,
        StoredRelativePath NVARCHAR(500) NOT NULL,
        FileSizeBytes BIGINT NOT NULL,
        UploadedByNIC NVARCHAR(50) NULL,
        UploadedByName NVARCHAR(150) NULL,
        UploadedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_UploadedUtc DEFAULT SYSUTCDATETIME()
    );
END
GO

IF COL_LENGTH('dbo.SLCG_Generals_Uploads', 'Category') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Generals_Uploads
    ADD Category NVARCHAR(50) NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_Category DEFAULT 'Generals';
END
GO

IF COL_LENGTH('dbo.SLCG_Generals_Uploads', 'DocumentSubject') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Generals_Uploads
    ADD DocumentSubject NVARCHAR(500) NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.SLCG_Generals_Uploads') AND name = 'IX_SLCG_Generals_Uploads_DocDate')
BEGIN
    CREATE INDEX IX_SLCG_Generals_Uploads_DocDate
        ON dbo.SLCG_Generals_Uploads (DocumentDate DESC, UploadID DESC);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.SLCG_Generals_Uploads') AND name = 'IX_SLCG_Generals_Uploads_Cat_DocDate')
BEGIN
    CREATE INDEX IX_SLCG_Generals_Uploads_Cat_DocDate
        ON dbo.SLCG_Generals_Uploads (Category, DocumentDate DESC, UploadID DESC);
END
GO

/* 2. System_Default_Access (All-Users Default View Facility) */
IF OBJECT_ID('dbo.System_Default_Access', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.System_Default_Access (
        PageUrl NVARCHAR(200) NOT NULL PRIMARY KEY,
        DisplayName NVARCHAR(200) NOT NULL,
        ModuleName NVARCHAR(150) NOT NULL,
        AllowAllUsers BIT NOT NULL CONSTRAINT DF_System_Default_Access_Allow DEFAULT 0,
        UpdatedBy NVARCHAR(100) NULL,
        UpdatedUtc DATETIME2 NOT NULL CONSTRAINT DF_System_Default_Access_UpdatedUtc DEFAULT SYSUTCDATETIME()
    );
END
GO

MERGE dbo.System_Default_Access AS target
USING (VALUES
    (N'/Individual_Portal_Quick_Access.aspx', N'Individual Portal Hub', N'Individual Portal', 1),
    (N'/Bar_Settlement_Recovery.aspx?bar=Officers&mode=myrecovery', N'Wardroom Bar Recovery (My Recovery)', N'Individual Portal', 1),
    (N'/Individual_Kit_Details.aspx', N'Individual Kit Details', N'Individual Portal', 1),
    (N'/SLCG_Generals_Memos.aspx', N'SLCG Generals / Signal / Memos Hub', N'SLCG Generals / Signal / Memos', 1),
    (N'/CoastGuardGenerals_View.aspx', N'Coast Guard Generals (View & Search)', N'SLCG Generals / Signal / Memos', 1),
    (N'/DailySignals_View.aspx', N'Daily Signals (View & Search)', N'SLCG Generals / Signal / Memos', 1),
    (N'/Officers_Bar_Quick_Access.aspx', N'Bar Management Speed Access Hub', N'Bar Management System', 0),
    (N'/Bill_Management_Quick_Access.aspx', N'Bill Management Speed Access Hub', N'Bill Management System', 0),
    (N'/Kit_Management_Quick_Access.aspx', N'Kit Management Speed Access Hub', N'Kit Management System', 0)
) AS src (PageUrl, DisplayName, ModuleName, AllowAllUsers)
ON target.PageUrl = src.PageUrl
WHEN NOT MATCHED THEN
    INSERT (PageUrl, DisplayName, ModuleName, AllowAllUsers)
    VALUES (src.PageUrl, src.DisplayName, src.ModuleName, src.AllowAllUsers);
GO

/* 3. Roles & ModuleRoleFunctionalities Schema + Composite Unique Index */
IF COL_LENGTH('dbo.Roles', 'ModuleName') IS NULL
    ALTER TABLE dbo.Roles ADD ModuleName NVARCHAR(150) NULL;
IF COL_LENGTH('dbo.Roles', 'Description') IS NULL
    ALTER TABLE dbo.Roles ADD Description NVARCHAR(300) NULL;
IF COL_LENGTH('dbo.Roles', 'IsAdminRole') IS NULL
    ALTER TABLE dbo.Roles ADD IsAdminRole BIT NOT NULL CONSTRAINT DF_Roles_IsAdminRole DEFAULT 0;
GO

DECLARE @uqRoleName NVARCHAR(200);
SELECT TOP 1 @uqRoleName = kc.name
FROM sys.key_constraints kc
INNER JOIN sys.index_columns ic ON kc.parent_object_id = ic.object_id AND kc.unique_index_id = ic.index_id
INNER JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE kc.parent_object_id = OBJECT_ID('dbo.Roles')
  AND kc.type = 'UQ'
GROUP BY kc.name
HAVING COUNT(*) = 1 AND MAX(c.name) = 'RoleName';

IF @uqRoleName IS NOT NULL
BEGIN
    EXEC('ALTER TABLE dbo.Roles DROP CONSTRAINT [' + @uqRoleName + ']');
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Roles') AND name = 'UQ_Roles_RoleName_ModuleName')
BEGIN
    CREATE UNIQUE INDEX UQ_Roles_RoleName_ModuleName ON dbo.Roles (RoleName, ModuleName);
END;
GO

IF OBJECT_ID('dbo.ModuleRoleFunctionalities', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ModuleRoleFunctionalities (
        RoleFuncID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        RoleID INT NOT NULL,
        PageUrl NVARCHAR(300) NOT NULL,
        PageName NVARCHAR(200) NOT NULL,
        AllowAccess BIT NOT NULL CONSTRAINT DF_ModuleRoleFuncs_Access DEFAULT 1,
        AllowActions BIT NOT NULL CONSTRAINT DF_ModuleRoleFuncs_Actions DEFAULT 0
    );
END
GO

IF OBJECT_ID('dbo.UserBarLocations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserBarLocations (
        UserBarLocationID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        NIC_Number NVARCHAR(30) NOT NULL,
        LocationID INT NOT NULL,
        StationName NVARCHAR(150) NOT NULL,
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_UserBarLocations_CreatedDate DEFAULT GETDATE()
    );
END
GO

/* 4. Seed Generals & Signals Roles */
DECLARE @rid INT;

-- Generals & Signals Admin
SELECT TOP 1 @rid = RoleID FROM dbo.Roles WHERE RoleName = N'Generals & Signals Admin' AND ISNULL(ModuleName, '') = N'SLCG Generals / Signal / Memos Admin';
IF @rid IS NULL
BEGIN
    INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate)
    VALUES (N'Generals & Signals Admin', N'SLCG Generals / Signal / Memos Admin', N'Upload, view, and delete Coast Guard Generals and Daily Signals PDFs', 0, 1, GETDATE());
    SET @rid = SCOPE_IDENTITY();
END
INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions)
SELECT @rid, v.PageUrl, v.PageName, 1, 1
FROM (VALUES
    (N'/CoastGuardGenerals_Upload.aspx', N'Coast Guard Generals (Upload & View)'),
    (N'/CoastGuardGenerals_Delete', N'Coast Guard Generals (Delete Facility)'),
    (N'/DailySignals_Upload.aspx', N'Daily Signals (Upload & View)'),
    (N'/DailySignals_Delete', N'Daily Signals (Delete Facility)')
) v(PageUrl, PageName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities f WHERE f.RoleID = @rid AND f.PageUrl = v.PageUrl);

-- Generals & Signals Editor (Upload & View, No Delete)
SET @rid = NULL;
SELECT TOP 1 @rid = RoleID FROM dbo.Roles WHERE RoleName = N'Generals & Signals Editor' AND ISNULL(ModuleName, '') = N'SLCG Generals / Signal / Memos Admin';
IF @rid IS NULL
BEGIN
    INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate)
    VALUES (N'Generals & Signals Editor', N'SLCG Generals / Signal / Memos Admin', N'Upload and view Coast Guard Generals and Daily Signals PDFs (no delete)', 0, 1, GETDATE());
    SET @rid = SCOPE_IDENTITY();
END
INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions)
SELECT @rid, v.PageUrl, v.PageName, 1, 1
FROM (VALUES
    (N'/CoastGuardGenerals_Upload.aspx', N'Coast Guard Generals (Upload & View)'),
    (N'/DailySignals_Upload.aspx', N'Daily Signals (Upload & View)')
) v(PageUrl, PageName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities f WHERE f.RoleID = @rid AND f.PageUrl = v.PageUrl);

-- Coast Guard General Admin
SET @rid = NULL;
SELECT TOP 1 @rid = RoleID FROM dbo.Roles WHERE RoleName = N'Coast Guard General Admin' AND ISNULL(ModuleName, '') = N'Admin - Coast Guard General';
IF @rid IS NULL
BEGIN
    INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate)
    VALUES (N'Coast Guard General Admin', N'Admin - Coast Guard General', N'Upload, view, and delete Coast Guard Generals PDFs', 0, 1, GETDATE());
    SET @rid = SCOPE_IDENTITY();
END
INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions)
SELECT @rid, v.PageUrl, v.PageName, 1, 1
FROM (VALUES
    (N'/CoastGuardGenerals_Upload.aspx', N'Coast Guard Generals (Upload & View)'),
    (N'/CoastGuardGenerals_Delete', N'Coast Guard Generals (Delete Facility)')
) v(PageUrl, PageName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities f WHERE f.RoleID = @rid AND f.PageUrl = v.PageUrl);

-- Daily Signals Admin
SET @rid = NULL;
SELECT TOP 1 @rid = RoleID FROM dbo.Roles WHERE RoleName = N'Daily Signals Admin' AND ISNULL(ModuleName, '') = N'Admin - Daily Signals';
IF @rid IS NULL
BEGIN
    INSERT INTO dbo.Roles (RoleName, ModuleName, Description, IsAdminRole, IsActive, CreatedDate)
    VALUES (N'Daily Signals Admin', N'Admin - Daily Signals', N'Upload, view, and delete Daily Signals PDFs', 0, 1, GETDATE());
    SET @rid = SCOPE_IDENTITY();
END
INSERT INTO dbo.ModuleRoleFunctionalities (RoleID, PageUrl, PageName, AllowAccess, AllowActions)
SELECT @rid, v.PageUrl, v.PageName, 1, 1
FROM (VALUES
    (N'/DailySignals_Upload.aspx', N'Daily Signals (Upload & View)'),
    (N'/DailySignals_Delete', N'Daily Signals (Delete Facility)')
) v(PageUrl, PageName)
WHERE NOT EXISTS (SELECT 1 FROM dbo.ModuleRoleFunctionalities f WHERE f.RoleID = @rid AND f.PageUrl = v.PageUrl);
GO

PRINT 'User_DB remote sync completed successfully.';
GO
