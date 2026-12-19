IF OBJECT_ID('dbo.Member_Sign_Up', 'U') IS NOT NULL
AND NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.Member_Sign_Up')
      AND name = 'IX_Member_Sign_Up_Login_Status'
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Member_Sign_Up_Login_Status
    ON dbo.Member_Sign_Up (Login_ID, U_Status)
    INCLUDE (NIC_Number, User_type, Clearance_level, Initials, SurName, NAVY_Official_Number, SLCG_Official_Number);
END;
GO
