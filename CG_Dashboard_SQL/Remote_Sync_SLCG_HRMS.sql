/*
===============================================================================
  CG_Dashboard - Remote SLCG_HRMS Schema Sync Script (SQL Server 2012+)
  Target Server : 10.200.1.210
  Target DB     : SLCG_HRMS (CGHRMS connection string)
  Safe to re-run (fully idempotent).
===============================================================================
*/
USE [SLCG_HRMS];
GO

SET NOCOUNT ON;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'FIRST_NAME') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD FIRST_NAME varchar(100) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'EYE_COLOR') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD EYE_COLOR varchar(30) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'NIC_OLD') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD NIC_OLD varchar(30) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'REASON_FOR_APPLY') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD REASON_FOR_APPLY varchar(100) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'CONTACT_NUMBERS') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD CONTACT_NUMBERS varchar(250) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'NEAREST_TOWN') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD NEAREST_TOWN varchar(100) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'EMAIL_ADDRESS') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD EMAIL_ADDRESS varchar(150) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'PHOTO_PATH') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD PHOTO_PATH nvarchar(500) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_ID_Issue_History', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_ID_Issue_History (
        IssueID INT IDENTITY(1,1) PRIMARY KEY,
        NIC VARCHAR(30) NOT NULL,
        SLN_NO VARCHAR(30) NULL,
        CardNo VARCHAR(50) NULL,
        RankRate VARCHAR(50) NULL,
        FullName VARCHAR(200) NULL,
        BaseShip VARCHAR(50) NULL,
        Designation VARCHAR(100) NULL,
        DateOfIssue DATE NOT NULL,
        ValidTill DATE NOT NULL,
        IssuedByNIC VARCHAR(30) NULL,
        IssuedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_ID_IssuedUtc DEFAULT SYSUTCDATETIME()
    );
    CREATE NONCLUSTERED INDEX IX_SLCG_ID_Issue_History_NIC ON dbo.SLCG_ID_Issue_History (NIC, IssueID DESC);
END;
GO

IF OBJECT_ID('dbo.SLCG_ID_Issue_History', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_ID_Issue_History', 'ReasonToIssue') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_ID_Issue_History ADD ReasonToIssue VARCHAR(50) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Training_Types', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Training_Types (
        TypeID INT IDENTITY(1,1) PRIMARY KEY,
        TypeName VARCHAR(100) NOT NULL CONSTRAINT UQ_SLCG_TrainTypeName UNIQUE
    );
    INSERT INTO dbo.SLCG_Training_Types (TypeName)
    VALUES ('OPERATIONAL'), ('TECHNICAL'), ('MANAGEMENT'), ('LEADERSHIP'), ('MARITIME SAFETY'), ('QUALIFICATION'), ('OTHER');
END;
GO

IF OBJECT_ID('dbo.Course_Allocation', 'U') IS NOT NULL AND COL_LENGTH('dbo.Course_Allocation', 'TrainingScope') IS NULL
BEGIN
    ALTER TABLE dbo.Course_Allocation ADD TrainingScope VARCHAR(20) NULL;
END;
GO

IF OBJECT_ID('dbo.Course_Allocation', 'U') IS NOT NULL AND COL_LENGTH('dbo.Course_Allocation', 'Institute') IS NULL
BEGIN
    ALTER TABLE dbo.Course_Allocation ADD Institute VARCHAR(200) NULL;
END;
GO

IF OBJECT_ID('dbo.Course_Allocation', 'U') IS NOT NULL AND COL_LENGTH('dbo.Course_Allocation', 'DurationText') IS NULL
BEGIN
    ALTER TABLE dbo.Course_Allocation ADD DurationText VARCHAR(50) NULL;
END;
GO

IF OBJECT_ID('dbo.SLCG_Person', 'U') IS NOT NULL AND COL_LENGTH('dbo.SLCG_Person', 'RecordStatus') IS NULL
BEGIN
    ALTER TABLE dbo.SLCG_Person ADD RecordStatus VARCHAR(20) NOT NULL CONSTRAINT DF_SLCG_Person_RecordStatus DEFAULT ('Active');
END;
GO

IF OBJECT_ID('dbo.SLCG_Availability_History', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SLCG_Availability_History (
        HistoryID INT IDENTITY(1,1) PRIMARY KEY,
        NATIONAL_ID VARCHAR(30) NOT NULL,
        OfficialNo VARCHAR(30) NULL,
        FullName VARCHAR(200) NULL,
        RankRate VARCHAR(50) NULL,
        BaseShip VARCHAR(50) NULL,
        AvailabilityStatus VARCHAR(30) NOT NULL,
        Reason NVARCHAR(300) NOT NULL,
        MarkedByNIC VARCHAR(30) NULL,
        MarkedUtc DATETIME2 NOT NULL CONSTRAINT DF_SLCG_Avail_MarkedUtc DEFAULT SYSUTCDATETIME()
    );
    CREATE INDEX IX_SLCG_Avail_History_NIC ON dbo.SLCG_Availability_History (NATIONAL_ID, HistoryID DESC);
END;
GO

PRINT 'Remote_Sync_SLCG_HRMS completed successfully.';
GO
