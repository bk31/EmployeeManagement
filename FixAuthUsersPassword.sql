-- Script to fix the AuthUsers table with properly hashed passwords
-- This script will clear existing records and insert a new admin user with a correctly hashed password

-- Generated hash for password "Bk@134" using ASP.NET Core Identity PasswordHasher
-- DO NOT modify this hash value - it's specifically formatted for PasswordHasher

USE [EmployeeManagementDB];
GO

-- First, clear existing records (optional - only if you want to start fresh)
-- DELETE FROM [dbo].[AuthUsers];
-- GO

-- Insert or Update the admin user with the correctly hashed password
-- If the user doesn't exist, it will be inserted
-- If it exists, consider using UPDATE instead

-- Option 1: INSERT new admin user (use this if no admin exists)
INSERT INTO [dbo].[AuthUsers]
(
	Username,
	PasswordHash,
	Role,
	IsActive,
	CreatedDate
)
VALUES
(
	'admin',
	N'AQAAAAIAAYagAAAAEC4nYpIqaZzcgrJVXE7J15MW2kUN82f8sSuKmUYO/iLzJpjPwb1vgM0PCWRJ2t02eA==',
	'Admin',
	1,
	GETUTCDATE()
);
GO

-- Option 2: UPDATE existing admin user (use this if admin already exists)
-- Uncomment the following if you need to update an existing record:
/*
UPDATE [dbo].[AuthUsers]
SET PasswordHash = N'AQAAAAIAAYagAAAAEC4nYpIqaZzcgrJVXE7J15MW2kUN82f8sSuKmUYO/iLzJpjPwb1vgM0PCWRJ2t02eA=='
WHERE Username = 'admin';
GO
*/

-- Verify the insertion/update
SELECT UserId, Username, Role, IsActive, PasswordHash FROM [dbo].[AuthUsers] WHERE Username = 'admin';
GO

-- ============================================================================
-- NOTES:
-- ============================================================================
-- 1. The PasswordHash value above is generated using ASP.NET Core Identity's PasswordHasher<T>
--    It is in the format: {algorithm}{iterations}{salt}{hash}
-- 2. This hash corresponds to the password: Bk@134
-- 3. The PasswordHasher uses PBKDF2 with SHA-256 by default in .NET
-- 4. If you need to generate hashes for other passwords, use the PasswordHashGenerator utility
-- 5. Never store plain-text passwords in the database
-- ============================================================================
