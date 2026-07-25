SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

IF DB_ID(N'ExamManagementDb') IS NULL
BEGIN
    CREATE DATABASE ExamManagementDb;
END;
GO

USE ExamManagementDb;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.TR_ExamDtls_RecalculateMaster', N'TR') IS NOT NULL
        DROP TRIGGER dbo.TR_ExamDtls_RecalculateMaster;

    IF OBJECT_ID(N'dbo.ExamDtls', N'U') IS NOT NULL DROP TABLE dbo.ExamDtls;
    IF OBJECT_ID(N'dbo.ExamMaster', N'U') IS NOT NULL DROP TABLE dbo.ExamMaster;
    IF OBJECT_ID(N'dbo.SubjectMst', N'U') IS NOT NULL DROP TABLE dbo.SubjectMst;
    IF OBJECT_ID(N'dbo.StudentMst', N'U') IS NOT NULL DROP TABLE dbo.StudentMst;

    CREATE TABLE dbo.StudentMst
    (
        StudentID   INT IDENTITY(1,1) NOT NULL,
        StudentName NVARCHAR(250) NOT NULL,
        Mail        NVARCHAR(320) NOT NULL,

        CONSTRAINT PK_StudentMst PRIMARY KEY (StudentID),
        CONSTRAINT CK_StudentMst_StudentName_Length
            CHECK (LEN(LTRIM(RTRIM(StudentName))) BETWEEN 5 AND 250)
    );

    CREATE UNIQUE INDEX UX_StudentMst_Mail
        ON dbo.StudentMst(Mail);

    CREATE TABLE dbo.SubjectMst
    (
        SubjectID   INT IDENTITY(1,1) NOT NULL,
        SubjectName NVARCHAR(150) NOT NULL,

        CONSTRAINT PK_SubjectMst PRIMARY KEY (SubjectID),
        CONSTRAINT CK_SubjectMst_SubjectName_NotBlank
            CHECK (LEN(LTRIM(RTRIM(SubjectName))) > 0)
    );

    CREATE UNIQUE INDEX UX_SubjectMst_SubjectName
        ON dbo.SubjectMst(SubjectName);

    CREATE TABLE dbo.ExamMaster
    (
        MasterID  INT IDENTITY(1,1) NOT NULL,
        StudentID INT NOT NULL,
        ExamYear  INT NOT NULL,
        TotalMark INT NOT NULL CONSTRAINT DF_ExamMaster_TotalMark DEFAULT (0),
        PassOrFail VARCHAR(4) NOT NULL CONSTRAINT DF_ExamMaster_PassOrFail DEFAULT ('FAIL'),
        CreateTime DATETIME2(0) NOT NULL CONSTRAINT DF_ExamMaster_CreateTime DEFAULT (SYSUTCDATETIME()),

        CONSTRAINT PK_ExamMaster PRIMARY KEY (MasterID),
        CONSTRAINT FK_ExamMaster_StudentMst
            FOREIGN KEY (StudentID) REFERENCES dbo.StudentMst(StudentID),
        CONSTRAINT UQ_ExamMaster_StudentID_ExamYear UNIQUE (StudentID, ExamYear),
        CONSTRAINT CK_ExamMaster_ExamYear CHECK (ExamYear BETWEEN 1900 AND 2100),
        CONSTRAINT CK_ExamMaster_TotalMark CHECK (TotalMark >= 0),
        CONSTRAINT CK_ExamMaster_PassOrFail CHECK (PassOrFail IN ('PASS', 'FAIL'))
    );

    CREATE TABLE dbo.ExamDtls
    (
        DtlsID    INT IDENTITY(1,1) NOT NULL,
        MasterID  INT NOT NULL,
        SubjectID INT NOT NULL,
        Marks     INT NOT NULL,

        CONSTRAINT PK_ExamDtls PRIMARY KEY (DtlsID),
        CONSTRAINT FK_ExamDtls_ExamMaster
            FOREIGN KEY (MasterID) REFERENCES dbo.ExamMaster(MasterID) ON DELETE CASCADE,
        CONSTRAINT FK_ExamDtls_SubjectMst
            FOREIGN KEY (SubjectID) REFERENCES dbo.SubjectMst(SubjectID),
        CONSTRAINT UQ_ExamDtls_MasterID_SubjectID UNIQUE (MasterID, SubjectID),
        CONSTRAINT CK_ExamDtls_Marks CHECK (Marks BETWEEN 0 AND 100)
    );

    INSERT INTO dbo.StudentMst (StudentName, Mail)
    VALUES
        (N'Abijo Mathew', N'abijo.mathew@example.com'),
        (N'Anjali Krishnan', N'anjali.krishnan@example.com'),
        (N'Farhan Ahmed', N'farhan.ahmed@example.com'),
        (N'Meera Nair', N'meera.nair@example.com'),
        (N'Rahul Varghese', N'rahul.varghese@example.com'),
        (N'Sneha Thomas', N'sneha.thomas@example.com');

    INSERT INTO dbo.SubjectMst (SubjectName)
    VALUES
        (N'Mathematics'),
        (N'English'),
        (N'Computer Science'),
        (N'Physics'),
        (N'Chemistry'),
        (N'Biology'),
        (N'Business Studies'),
        (N'Accountancy');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

/*
  Database safety net:
  whenever ExamDtls is inserted, updated, or deleted, ExamMaster is recalculated.
  The API also calculates these values before saving, so the client can never submit them.
*/
CREATE TRIGGER dbo.TR_ExamDtls_RecalculateMaster
ON dbo.ExamDtls
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH AffectedMasters AS
    (
        SELECT MasterID FROM inserted
        UNION
        SELECT MasterID FROM deleted
    ),
    Aggregates AS
    (
        SELECT
            d.MasterID,
            SUM(d.Marks) AS TotalMark,
            COUNT(*) AS SubjectCount,
            SUM(CASE WHEN d.Marks >= 25 THEN 1 ELSE 0 END) AS PassedSubjectCount
        FROM dbo.ExamDtls d
        INNER JOIN AffectedMasters a ON a.MasterID = d.MasterID
        GROUP BY d.MasterID
    )
    UPDATE m
       SET m.TotalMark = ISNULL(a.TotalMark, 0),
           m.PassOrFail = CASE
               WHEN ISNULL(a.SubjectCount, 0) > 0
                    AND a.PassedSubjectCount = a.SubjectCount THEN 'PASS'
               ELSE 'FAIL'
           END
    FROM dbo.ExamMaster m
    INNER JOIN AffectedMasters affected ON affected.MasterID = m.MasterID
    LEFT JOIN Aggregates a ON a.MasterID = m.MasterID;
END;
GO

SELECT 'Database setup completed successfully.' AS Message;
SELECT * FROM dbo.StudentMst ORDER BY StudentName;
SELECT * FROM dbo.SubjectMst ORDER BY SubjectName;
GO
