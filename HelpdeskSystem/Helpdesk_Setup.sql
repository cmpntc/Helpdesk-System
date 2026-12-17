IF DB_ID(N'HelpdeskDb') IS NULL
BEGIN
    CREATE DATABASE HelpdeskDb;
END
GO

USE HelpdeskDb;
GO

IF OBJECT_ID(N'dbo.Tickets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tickets
    (
        TicketId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL,
        TicketTitle NVARCHAR(150) NOT NULL,
        Status NVARCHAR(20) NOT NULL
            CONSTRAINT CK_Tickets_Status
            CHECK (Status IN (N'OPEN', N'IN PROGRESS', N'CLOSED')),
        CreatedAt DATETIME2 NOT NULL
            CONSTRAINT DF_Tickets_CreatedAt DEFAULT SYSDATETIME(),
        CONSTRAINT CK_Tickets_Title_NotBlank
            CHECK (LEN(LTRIM(RTRIM(TicketTitle))) > 0)
    );
END
GO

SELECT TicketId, Username, TicketTitle, Status, CreatedAt
FROM dbo.Tickets
ORDER BY TicketId DESC;
GO
