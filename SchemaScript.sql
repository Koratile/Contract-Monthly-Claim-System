-- =============================================
-- CMCS Database Schema Script
-- Contract Monthly Claim System
-- =============================================

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS(SELECT name FROM sys.databases WHERE name = 'CMCSDatabase')
BEGIN
    CREATE DATABASE CMCSDatabase;
END
GO

USE CMCSDatabase;
GO

-- =============================================
-- Users table (HR creates all accounts)
-- =============================================
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('HR','Lecturer','Coordinator','Manager')),
    HourlyRate DECIMAL(10,2) NULL, -- Only lecturers have rates
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETDATE()
);
GO

-- =============================================
-- Claims table (Lecturers submit claims)
-- HourlyRate is pulled from Users table, not input manually
-- =============================================
CREATE TABLE Claims (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    MonthYear DATE NOT NULL,
    Hours DECIMAL(8,2) NOT NULL CHECK (Hours >= 0 AND Hours <= 180),
    Rate DECIMAL(10,2) NOT NULL, -- pulled from Users at insert
    Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Submitted','Pending','Approved','Rejected','Processed')),
    SubmitDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    ApprovedDate DATETIME2 NULL,
    AdditionalNotes NVARCHAR(500) NULL,
    TotalAmount AS (Hours * Rate) PERSISTED,
    CONSTRAINT FK_Claims_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
GO

-- =============================================
-- Documents table (supporting uploads)
-- =============================================
CREATE TABLE Documents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClaimId INT NOT NULL,
    FileName NVARCHAR(255) NOT NULL,
    StoragePath NVARCHAR(500) NOT NULL,
    FileSize BIGINT NOT NULL,
    ContentType NVARCHAR(100) NOT NULL,
    UploadDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Documents_Claims FOREIGN KEY (ClaimId) REFERENCES Claims(Id) ON DELETE CASCADE
);
GO

-- =============================================
-- Approvals table (Coordinator/Manager workflow)
-- =============================================
CREATE TABLE Approvals (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ClaimId INT NOT NULL,
    ApproverId INT NOT NULL,
    Decision NVARCHAR(20) NOT NULL CHECK (Decision IN ('Approved','Rejected')),
    Comments NVARCHAR(500) NULL,
    DecisionDate DATETIME2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Approvals_Claims FOREIGN KEY (ClaimId) REFERENCES Claims(Id) ON DELETE CASCADE,
    CONSTRAINT FK_Approvals_Users FOREIGN KEY (ApproverId) REFERENCES Users(Id)
);
GO

-- =============================================
-- Indexes for performance
-- =============================================
CREATE INDEX IX_Claims_UserId ON Claims(UserId);
CREATE INDEX IX_Claims_Status ON Claims(Status);
CREATE INDEX IX_Claims_MonthYear ON Claims(MonthYear);
CREATE INDEX IX_Documents_ClaimId ON Documents(ClaimId);
CREATE INDEX IX_Approvals_ClaimId ON Approvals(ClaimId);
CREATE INDEX IX_Users_Email ON Users(Email);
CREATE INDEX IX_Users_Role ON Users(Role);
GO

-- =============================================
-- Reporting Views
-- =============================================
CREATE VIEW vw_ClaimReports AS
SELECT 
    c.Id AS ClaimId,
    u.FirstName + ' ' + u.LastName AS LecturerName,
    u.Email AS LecturerEmail,
    c.MonthYear,
    c.Hours,
    c.TotalAmount,
    c.Status,
    c.SubmitDate,
    c.ApprovedDate,
    c.AdditionalNotes,
    (SELECT COUNT(*) FROM Documents d WHERE d.ClaimId = c.Id) AS DocumentCount,
    (SELECT COUNT(*) FROM Approvals a WHERE a.ClaimId = c.Id AND a.Decision = 'Approved') AS ApprovalCount
FROM Claims c
INNER JOIN Users u ON c.UserId = u.Id;
GO

CREATE VIEW vw_PayrollSummary AS
SELECT 
    u.FirstName + ' ' + u.LastName AS LecturerName,
    u.Email,
    SUM(c.TotalAmount) AS TotalPaid,
    COUNT(*) AS ClaimsProcessed
FROM Claims c
INNER JOIN Users u ON c.UserId = u.Id
WHERE c.Status = 'Processed'
GROUP BY u.FirstName, u.LastName, u.Email;
GO

PRINT 'Database schema created successfully!';
