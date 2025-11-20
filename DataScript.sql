USE CMCSDatabase;
GO

-- =============================================
-- Reset tables (clear old data + reseed identities)
-- =============================================
DELETE FROM Approvals;
DELETE FROM Documents;
DELETE FROM Claims;
DELETE FROM Users;

DBCC CHECKIDENT ('Users', RESEED, 0);
DBCC CHECKIDENT ('Claims', RESEED, 0);
DBCC CHECKIDENT ('Approvals', RESEED, 0);
DBCC CHECKIDENT ('Documents', RESEED, 0);
GO

-- =============================================
-- Insert Users (HR, Lecturers, Coordinators, Managers)
-- All passwords are plain text: hr123
-- =============================================

-- HR Super User (Id = 1)
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, HourlyRate)
VALUES ('HR','Administrator','hr@cmcs.com','hr123','HR',NULL);

-- Lecturers (Ids = 2–5)
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, HourlyRate)
VALUES 
('Sarah','Johnson','sarah.johnson@university.com','hr123','Lecturer',280.00),
('Michael','Brown','michael.brown@university.com','hr123','Lecturer',320.00),
('Emily','Davis','emily.davis@university.com','hr123','Lecturer',295.00),
('James','Wilson','james.wilson@university.com','hr123','Lecturer',310.00);

-- Coordinators (Ids = 6–7)
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, HourlyRate)
VALUES 
('Lisa','Thompson','lisa.thompson@university.com','hr123','Coordinator',NULL),
('David','Clark','david.clark@university.com','hr123','Coordinator',NULL);

-- Managers (Ids = 8–9)
INSERT INTO Users (FirstName, LastName, Email, PasswordHash, Role, HourlyRate)
VALUES 
('Robert','Taylor','robert.taylor@university.com','hr123','Manager',NULL),
('Jennifer','Lee','jennifer.lee@university.com','hr123','Manager',NULL);
GO

-- =============================================
-- Insert Claims (Lecturers only: Ids 2–5)
-- Status is NVARCHAR(50): Approved/Rejected
-- =============================================
INSERT INTO Claims (UserId, MonthYear, Hours, Rate, Status, SubmitDate, AdditionalNotes)
VALUES 
(2, '2025-01-01', 45.5, 280.00, 'Approved', '2025-01-05', 'Teaching + exam marking'),
(3, '2025-01-01', 52.0, 320.00, 'Approved', '2025-01-07', 'Research supervision'),
(4, '2025-01-01', 36.0, 295.00, 'Rejected', '2025-01-06', 'Insufficient documentation'),
(5, '2025-01-01', 42.0, 310.00, 'Approved', '2025-01-08', 'Guest lectures');
GO

-- =============================================
-- Insert Approvals (Coordinator/Manager decisions)
-- Decision is NVARCHAR(50): Approved/Rejected
-- =============================================
INSERT INTO Approvals (ClaimId, ApproverId, Decision, Comments, DecisionDate)
VALUES 
(1, 6, 'Approved', 'Verified with documentation', '2025-01-10'),
(1, 8, 'Approved', 'Final approval granted', '2025-01-12'),
(2, 6, 'Approved', 'Hours verified', '2025-01-11'),
(2, 8, 'Approved', 'Approved for payment', '2025-01-13'),
(3, 6, 'Rejected', 'Missing supporting docs', '2025-01-09'),
(4, 6, 'Approved', 'All documentation in order', '2025-01-14'),
(4, 8, 'Approved', 'Approved for disbursement', '2025-01-16');
GO

-- =============================================
-- Insert Documents (supporting uploads)
-- =============================================
INSERT INTO Documents (ClaimId, FileName, StoragePath, FileSize, ContentType, UploadDate)
VALUES 
(1, 'timesheet_january.pdf', '/uploads/1/timesheet.pdf', 2048576, 'application/pdf', '2025-01-05'),
(2, 'research_hours.xlsx', '/uploads/2/research_hours.xlsx', 1024000, 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', '2025-01-07'),
(4, 'lecture_schedule.pdf', '/uploads/4/schedule.pdf', 1536000, 'application/pdf', '2025-01-08');
GO

PRINT 'Sample data inserted successfully!';
PRINT '=== LOGIN CREDENTIALS ===';
PRINT 'HR: hr@cmcs.com / hr123';
PRINT 'Lecturer: sarah.johnson@university.com / hr123';
PRINT 'Coordinator: lisa.thompson@university.com / hr123';
PRINT 'Manager: robert.taylor@university.com / hr123';
PRINT '=== ALL PASSWORDS: hr123 (plain text) ===';

SELECT * FROM Users;