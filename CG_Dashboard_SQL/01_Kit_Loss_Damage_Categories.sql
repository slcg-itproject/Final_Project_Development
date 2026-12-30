USE [KitManagementDB];
GO

IF OBJECT_ID('dbo.Kit_Loss_Damage_Options', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Kit_Loss_Damage_Options (
        OptionID INT IDENTITY(1,1) PRIMARY KEY,
        OptionKind NVARCHAR(40) NOT NULL,
        OptionName NVARCHAR(80) NOT NULL,
        SortOrder INT NOT NULL CONSTRAINT DF_Kit_LossDamage_OptSort DEFAULT (10),
        IsActive BIT NOT NULL CONSTRAINT DF_Kit_LossDamage_OptActive DEFAULT (1),
        CreatedBy NVARCHAR(100) NULL,
        CreatedDate DATETIME NOT NULL CONSTRAINT DF_Kit_LossDamage_OptCreated DEFAULT (GETDATE()),
        ModifiedBy NVARCHAR(100) NULL,
        ModifiedDate DATETIME NULL,
        CONSTRAINT UQ_Kit_LossDamage_Option UNIQUE (OptionKind, OptionName)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Loss_Damage_Options WHERE OptionKind = N'INCIDENT_TYPE')
BEGIN
    INSERT INTO dbo.Kit_Loss_Damage_Options (OptionKind, OptionName, SortOrder, IsActive, CreatedBy)
    VALUES
        (N'INCIDENT_TYPE', N'Loss', 10, 1, N'system'),
        (N'INCIDENT_TYPE', N'Damage', 20, 1, N'system'),
        (N'INCIDENT_TYPE', N'Condemned / Unserviceable', 30, 1, N'system'),
        (N'INCIDENT_TYPE', N'Expired / Obsolete', 40, 1, N'system');
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Kit_Loss_Damage_Options WHERE OptionKind = N'RECOVERY_ACTION')
BEGIN
    INSERT INTO dbo.Kit_Loss_Damage_Options (OptionKind, OptionName, SortOrder, IsActive, CreatedBy)
    VALUES
        (N'RECOVERY_ACTION', N'Board of Survey / Write-Off', 10, 1, N'system'),
        (N'RECOVERY_ACTION', N'Recovery from Pay', 20, 1, N'system'),
        (N'RECOVERY_ACTION', N'Free Replacement', 30, 1, N'system'),
        (N'RECOVERY_ACTION', N'Pending Inquiry', 40, 1, N'system');
END;
GO
