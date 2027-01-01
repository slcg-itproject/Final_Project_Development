/*
===============================================================================
  CG_Dashboard - Remote Database Sync Script (SQL Server 2012 / 11.0.2100+)
  Target Server : 10.200.1.210
  Target DB     : User_DB (CGDash connection string)
  Safe to re-run (fully idempotent).
===============================================================================
*/
USE [User_DB];
GO

SET NOCOUNT ON;
GO

/* ============================================================================
   1. ASSET MANAGEMENT REGISTRY TABLES & COLUMNS
   ============================================================================ */
IF OBJECT_ID('dbo.Asset_Departments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Departments (
        DepartmentID INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(120) NOT NULL CONSTRAINT UQ_Asset_DeptName UNIQUE,
        BaseShipName NVARCHAR(150) NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_DeptSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_DeptActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_DeptCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Departments (DepartmentName, SortOrder, IsActive, CreatedByName)
    VALUES
        (N'IT & Communication', 10, 1, N'system'),
        (N'Logistics & Supply', 20, 1, N'system'),
        (N'Engineering', 30, 1, N'system'),
        (N'Operations', 40, 1, N'system'),
        (N'Administration', 50, 1, N'system'),
        (N'Medical', 60, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Departments', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Departments', 'BaseShipName') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Departments ADD BaseShipName NVARCHAR(150) NULL;
END;
GO

IF OBJECT_ID('dbo.Asset_User_Department_Access', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_User_Department_Access (
        AccessID INT IDENTITY(1,1) PRIMARY KEY,
        NIC_Number NVARCHAR(50) NOT NULL,
        DepartmentID INT NOT NULL CONSTRAINT FK_AssetAccess_Dept FOREIGN KEY REFERENCES dbo.Asset_Departments(DepartmentID),
        CanView BIT NOT NULL CONSTRAINT DF_AssetAccess_View DEFAULT (1),
        CanAdd BIT NOT NULL CONSTRAINT DF_AssetAccess_Add DEFAULT (0),
        CanManage BIT NOT NULL CONSTRAINT DF_AssetAccess_Manage DEFAULT (0),
        CanDelete BIT NOT NULL CONSTRAINT DF_AssetAccess_Delete DEFAULT (0),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_AssetAccess_Created DEFAULT SYSUTCDATETIME(),
        CONSTRAINT UQ_Asset_UserDept UNIQUE (NIC_Number, DepartmentID)
    );
END;
GO

IF OBJECT_ID('dbo.Asset_User_Department_Access', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_User_Department_Access', 'CanAdd') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_User_Department_Access ADD CanAdd BIT NOT NULL CONSTRAINT DF_AssetAccess_Add DEFAULT (0);
END;
GO

IF OBJECT_ID('dbo.Asset_User_Department_Access', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_User_Department_Access', 'CanDelete') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_User_Department_Access ADD CanDelete BIT NOT NULL CONSTRAINT DF_AssetAccess_Delete DEFAULT (0);
    EXEC(N'UPDATE dbo.Asset_User_Department_Access SET CanDelete = CanManage;');
END;
GO

IF OBJECT_ID('dbo.Asset_Categories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Categories (
        CategoryID INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_CatName UNIQUE,
        CodePrefix NVARCHAR(30) NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_CatSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_CatActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_CatCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Categories (CategoryName, SortOrder, IsActive, CreatedByName)
    VALUES
        (N'IT Equipment', 10, 1, N'system'),
        (N'Furniture', 20, 1, N'system'),
        (N'Office Equipment', 30, 1, N'system'),
        (N'Vehicle / Vessel', 40, 1, N'system'),
        (N'Machinery / Tools', 50, 1, N'system'),
        (N'Communication Gear', 60, 1, N'system'),
        (N'Other', 70, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Categories', 'U') IS NOT NULL AND COL_LENGTH('dbo.Asset_Categories', 'CodePrefix') IS NULL
BEGIN
    ALTER TABLE dbo.Asset_Categories ADD CodePrefix NVARCHAR(30) NULL;
END;
GO

UPDATE dbo.Asset_Categories
SET CodePrefix = CASE
    WHEN CategoryName = N'Computer' THEN N'CG-COM-'
    WHEN CategoryName = N'Printer' THEN N'CG-PRI-'
    WHEN CategoryName = N'UPS' THEN N'CG-UPS-'
    WHEN CategoryName = N'IT Equipment' THEN N'CG-IT-'
    WHEN CategoryName = N'Furniture' THEN N'CG-FUR-'
    WHEN CategoryName = N'Office Equipment' THEN N'CG-OFF-'
    WHEN CategoryName = N'Vehicle / Vessel' THEN N'CG-VEH-'
    WHEN CategoryName = N'Machinery / Tools' THEN N'CG-MAC-'
    WHEN CategoryName = N'Communication Gear' THEN N'CG-CMG-'
    WHEN CategoryName = N'Other' THEN N'CG-OTH-'
    ELSE N'CG-' + UPPER(LEFT(REPLACE(CategoryName, N' ', N''), 3)) + N'-'
END
WHERE CodePrefix IS NULL;
GO

IF OBJECT_ID('dbo.Asset_Purchase_Types', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Purchase_Types (
        PurchaseTypeID INT IDENTITY(1,1) PRIMARY KEY,
        PurchaseTypeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_PurchaseTypeName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_PurchaseTypeSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_PurchaseTypeActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_PurchaseTypeCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Purchase_Types (PurchaseTypeName, SortOrder, IsActive, CreatedByName)
    VALUES
        (N'Direct Purchase', 10, 1, N'system'),
        (N'Donation', 20, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Makes', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Makes (
        MakeID INT IDENTITY(1,1) PRIMARY KEY,
        MakeName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_MakeName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_MakeSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_MakeActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_MakeCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Makes (MakeName, SortOrder, IsActive, CreatedByName)
    VALUES (N'HP', 10, 1, N'system'), (N'Dell', 20, 1, N'system'), (N'Lenovo', 30, 1, N'system'), (N'Canon', 40, 1, N'system'), (N'Epson', 50, 1, N'system'), (N'APC', 60, 1, N'system'), (N'Other', 70, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Models', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Models (
        ModelID INT IDENTITY(1,1) PRIMARY KEY,
        ModelName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_ModelName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_ModelSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_ModelActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_ModelCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Models (ModelName, SortOrder, IsActive, CreatedByName)
    VALUES (N'OptiPlex', 10, 1, N'system'), (N'ProDesk', 20, 1, N'system'), (N'ThinkCentre', 30, 1, N'system'), (N'LaserJet', 40, 1, N'system'), (N'Smart-UPS', 50, 1, N'system'), (N'Other', 60, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Companies', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Companies (
        CompanyID INT IDENTITY(1,1) PRIMARY KEY,
        CompanyName NVARCHAR(120) NOT NULL CONSTRAINT UQ_Asset_CompanyName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_CompanySort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_CompanyActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_CompanyCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Companies (CompanyName, SortOrder, IsActive, CreatedByName)
    VALUES (N'Metropolitan', 10, 1, N'system'), (N'Singer', 20, 1, N'system'), (N'Abans', 30, 1, N'system'), (N'Softlogic', 40, 1, N'system'), (N'Other', 50, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Statuses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Statuses (
        StatusID INT IDENTITY(1,1) PRIMARY KEY,
        StatusName NVARCHAR(100) NOT NULL CONSTRAINT UQ_Asset_StatusName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_StatusSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_StatusActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_StatusCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Statuses (StatusName, SortOrder, IsActive, CreatedByName)
    VALUES (N'OP', 10, 1, N'system'), (N'Non OP', 20, 1, N'system'), (N'Place', 30, 1, N'system'), (N'G47 Action', 40, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Bases_Ships', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Bases_Ships (
        BaseShipID INT IDENTITY(1,1) PRIMARY KEY,
        BaseShipName NVARCHAR(150) NOT NULL CONSTRAINT UQ_Asset_BaseShipName UNIQUE,
        SortOrder INT NOT NULL CONSTRAINT DF_Asset_BaseShipSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Asset_BaseShipActive DEFAULT (1),
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_Asset_BaseShipCreated DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Asset_Bases_Ships (BaseShipName, SortOrder, IsActive, CreatedByName)
    VALUES (N'SLCG Headquarters', 10, 1, N'system'), (N'SLCG Suraksha', 20, 1, N'system'), (N'SLCG Samudra Raksha', 30, 1, N'system'), (N'SLCG Kirinda', 40, 1, N'system'), (N'SLCG Galle', 50, 1, N'system'), (N'Other', 60, 1, N'system');
END;
GO

IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Registry_Items (
        AssetID INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentID INT NOT NULL CONSTRAINT FK_AssetItems_Dept FOREIGN KEY REFERENCES dbo.Asset_Departments(DepartmentID),
        AssetCode NVARCHAR(60) NOT NULL,
        AssetName NVARCHAR(200) NOT NULL,
        AssetCategory NVARCHAR(100) NOT NULL,
        SerialNumber NVARCHAR(120) NULL,
        LocationStation NVARCHAR(150) NULL,
        Quantity INT NOT NULL CONSTRAINT DF_AssetItems_Qty DEFAULT (1),
        UnitValue DECIMAL(18,2) NOT NULL CONSTRAINT DF_AssetItems_Val DEFAULT (0),
        PurchaseDate DATE NULL,
        ConditionStatus NVARCHAR(50) NOT NULL CONSTRAINT DF_AssetItems_Cond DEFAULT (N'Serviceable'),
        CustodianName NVARCHAR(150) NULL,
        Remarks NVARCHAR(500) NULL,
        CreatedByNIC NVARCHAR(50) NULL,
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_AssetItems_Created DEFAULT SYSUTCDATETIME(),
        ModifiedByNIC NVARCHAR(50) NULL,
        ModifiedByName NVARCHAR(150) NULL,
        ModifiedUtc DATETIME2 NULL
    );
    CREATE INDEX IX_Asset_Items_Dept ON dbo.Asset_Registry_Items (DepartmentID, AssetCode);
END;
GO

IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'PurchaseType') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD PurchaseType NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'MakeName') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD MakeName NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'ModelName') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD ModelName NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'CompanyName') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD CompanyName NVARCHAR(120) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'WarrantyPeriod') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD WarrantyPeriod NVARCHAR(60) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'AssetStatus') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD AssetStatus NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'IsWrittenOff') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD IsWrittenOff BIT NOT NULL CONSTRAINT DF_AssetItems_WrittenOff DEFAULT (0);
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'G47RefNo') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD G47RefNo NVARCHAR(100) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'G47Date') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD G47Date DATE NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'G47Remarks') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD G47Remarks NVARCHAR(500) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'G47PlacedByName') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD G47PlacedByName NVARCHAR(150) NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'G47PlacedUtc') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD G47PlacedUtc DATETIME2 NULL;
    IF COL_LENGTH('dbo.Asset_Registry_Items', 'BaseShipName') IS NULL
        ALTER TABLE dbo.Asset_Registry_Items ADD BaseShipName NVARCHAR(150) NULL;
END;
GO

IF OBJECT_ID('dbo.Asset_Registry_Items', 'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Asset_Registry_Items') AND name = 'IX_Asset_Items_Active_Dept')
BEGIN
    CREATE INDEX IX_Asset_Items_Active_Dept
        ON dbo.Asset_Registry_Items (DepartmentID, IsWrittenOff, AssetStatus);
END;
GO

IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Asset_Repairs (
        RepairID INT IDENTITY(1,1) PRIMARY KEY,
        AssetID INT NOT NULL CONSTRAINT FK_AssetRepairs_Item FOREIGN KEY REFERENCES dbo.Asset_Registry_Items(AssetID) ON DELETE CASCADE,
        DepartmentID INT NOT NULL,
        EndUserNIC NVARCHAR(50) NULL,
        EndUserDisplay NVARCHAR(200) NULL,
        RepairStatus NVARCHAR(50) NOT NULL,
        RepairType NVARCHAR(50) NOT NULL,
        RepairCompanyMode NVARCHAR(30) NOT NULL,
        ExternalCompanyName NVARCHAR(120) NULL,
        DateHandedToRepair DATE NULL,
        DateHandedToEndUser DATE NULL,
        RepairRemarks NVARCHAR(500) NULL,
        CreatedByNIC NVARCHAR(50) NULL,
        CreatedByName NVARCHAR(150) NULL,
        CreatedUtc DATETIME2 NOT NULL CONSTRAINT DF_AssetRepairs_Created DEFAULT SYSUTCDATETIME(),
        ModifiedByNIC NVARCHAR(50) NULL,
        ModifiedByName NVARCHAR(150) NULL,
        ModifiedUtc DATETIME2 NULL
    );
    CREATE INDEX IX_Asset_Repairs_Asset ON dbo.Asset_Repairs (AssetID, DepartmentID);
END;
GO

IF OBJECT_ID('dbo.Asset_Repairs', 'U') IS NOT NULL
BEGIN
    IF COL_LENGTH('dbo.Asset_Repairs', 'HandedOverToBaseShip') IS NULL
        ALTER TABLE dbo.Asset_Repairs ADD HandedOverToBaseShip NVARCHAR(150) NULL;
    IF COL_LENGTH('dbo.Asset_Repairs', 'HandedOverToUser') IS NULL
        ALTER TABLE dbo.Asset_Repairs ADD HandedOverToUser NVARCHAR(150) NULL;
    IF COL_LENGTH('dbo.Asset_Repairs', 'DateRepairCompleted') IS NULL
        ALTER TABLE dbo.Asset_Repairs ADD DateRepairCompleted DATE NULL;
    IF COL_LENGTH('dbo.Asset_Repairs', 'DateSentToExternal') IS NULL
        ALTER TABLE dbo.Asset_Repairs ADD DateSentToExternal DATE NULL;
    IF COL_LENGTH('dbo.Asset_Repairs', 'DateReceivedFromExternal') IS NULL
        ALTER TABLE dbo.Asset_Repairs ADD DateReceivedFromExternal DATE NULL;
END;
GO

/* ============================================================================
   2. DOCUMENT UPLOADS (SLCGO, GENERALS, SIGNALS, FORMS, MEMOS, MINUTES)
   ============================================================================ */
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
END;
GO

IF OBJECT_ID('dbo.SLCG_Generals_Uploads', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Generals_Uploads', 'Category') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Generals_Uploads
    ADD Category NVARCHAR(50) NOT NULL CONSTRAINT DF_SLCG_Generals_Uploads_Category DEFAULT 'Generals';
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.SLCG_Generals_Uploads') AND name = 'IX_SLCG_Generals_Uploads_DocDate')
BEGIN
    CREATE INDEX IX_SLCG_Generals_Uploads_DocDate
        ON dbo.SLCG_Generals_Uploads (DocumentDate DESC, UploadID DESC);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.SLCG_Generals_Uploads') AND name = 'IX_SLCG_Generals_Uploads_Cat_DocDate')
BEGIN
    CREATE INDEX IX_SLCG_Generals_Uploads_Cat_DocDate
        ON dbo.SLCG_Generals_Uploads (Category, DocumentDate DESC, UploadID DESC);
END;
GO

/* ============================================================================
   3. SYSTEM DEFAULT ACCESS ENTRIES (FOR NEW DOCUMENT VIEWS & ASSET HUB)
   ============================================================================ */
IF OBJECT_ID('dbo.System_Default_Access', 'U') IS NOT NULL
BEGIN
    MERGE dbo.System_Default_Access AS target
    USING (VALUES
        (N'/Asset_Management_Quick_Access.aspx', N'Asset Management Hub', N'Asset Management System', 0),
        (N'/Asset_Management_Registry.aspx', N'Asset Management Registry', N'Asset Management System', 0),
        (N'/SLCGO_View.aspx', N'SLCGO (View & Search)', N'SLCG Generals / Signal / Memos', 1),
        (N'/FormsAndDocuments_View.aspx', N'Forms & Documents (View & Search)', N'SLCG Generals / Signal / Memos', 1),
        (N'/Memorandums_View.aspx', N'Memorandums (View & Search)', N'SLCG Generals / Signal / Memos', 1),
        (N'/MinutesOfMeeting_View.aspx', N'Minutes of Meeting (View & Search)', N'SLCG Generals / Signal / Memos', 1)
    ) AS src (PageUrl, DisplayName, ModuleName, AllowAllUsers)
    ON target.PageUrl = src.PageUrl
    WHEN NOT MATCHED THEN
        INSERT (PageUrl, DisplayName, ModuleName, AllowAllUsers)
        VALUES (src.PageUrl, src.DisplayName, src.ModuleName, src.AllowAllUsers);
END;
GO

/* ============================================================================
   4. LOGIN & RBAC PERFORMANCE INDEXES
   ============================================================================ */
IF OBJECT_ID('dbo.Member_Sign_Up', 'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.Member_Sign_Up') AND name = 'IX_Member_Sign_Up_Login_Status_Cov')
BEGIN
    CREATE NONCLUSTERED INDEX IX_Member_Sign_Up_Login_Status_Cov
        ON dbo.Member_Sign_Up (Login_ID, U_Status)
        INCLUDE (UPassword, NIC_Number, User_type, Clearance_level, Initials, SurName, NAVY_Official_Number, SLCG_Official_Number);
END;
GO

IF OBJECT_ID('dbo.UserPagePermissions', 'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.UserPagePermissions') AND name = 'IX_UserPagePermissions_NIC_Cov')
BEGIN
    CREATE NONCLUSTERED INDEX IX_UserPagePermissions_NIC_Cov
        ON dbo.UserPagePermissions (NIC_Number)
        INCLUDE (PageUrl, AllowAccess, AllowActions, ModifiedDate, CreatedDate);
END;
GO

IF OBJECT_ID('dbo.SLCG_Registration_User_Access', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Registration_User_Access (
        AccessID INT IDENTITY(1,1) PRIMARY KEY,
        UserNIC VARCHAR(30) NOT NULL CONSTRAINT UQ_SLCG_Reg_UserNIC UNIQUE,
        AccessLevel NVARCHAR(50) NOT NULL,
        GrantedByNIC VARCHAR(30) NULL,
        UpdatedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Reg_Updated DEFAULT SYSUTCDATETIME()
    );
END;
GO

PRINT 'Remote_Sync_Asset_And_Documents_User_DB completed successfully.';
GO
