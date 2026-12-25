# EmployeeManagement - Password Hash Fix Guide

## Problem Summary

The application was throwing a `System.FormatException` with the message:
```
The input is not a valid Base-64 string as it contains a non-base 64 character, 
more than two padding characters, or an illegal character among the padding characters.
```

This occurred in `AuthService.ValidateCredentialsAsync()` when attempting to verify a user's password using ASP.NET Core Identity's `PasswordHasher<AuthUser>`.

## Root Cause

The password hashes stored in the `AuthUsers` table in SQL Server are **not in the correct ASP.NET Core Identity format**. The `PasswordHasher<T>` class expects hashes in a specific format with Base64-encoded components, but the database contains invalid or malformed hashes.

## Solution

### Step 1: Run the SQL Script

Execute the SQL script provided: `FixAuthUsersPassword.sql`

The script will:
- Insert or update the admin user with a correctly hashed password
- The hash corresponds to: **Username: `admin`, Password: `Bk@134`**

```sql
INSERT INTO [dbo].[AuthUsers]
(Username, PasswordHash, Role, IsActive, CreatedDate)
VALUES
(
	'admin',
	N'AQAAAAIAAYagAAAAEC4nYpIqaZzcgrJVXE7J15MW2kUN82f8sSuKmUYO/iLzJpjPwb1vgM0PCWRJ2t02eA==',
	'Admin',
	1,
	GETUTCDATE()
);
```

### Step 2: Generate Hashes for Other Users

If you need to create or update passwords for other users, use the `PasswordHashGenerator` utility:

**To generate a hash with custom credentials:**
```bash
cd D:\Azure_prep\EmployeeManagement
dotnet run --project PasswordHashGenerator -- MyPassword123 username
```

**Default usage (for admin/Bk@134):**
```bash
dotnet run --project PasswordHashGenerator
```

This utility will output both the generated hash and the SQL statements needed to insert or update users.

### Step 3: Verify the Fix

After running the SQL script, test the login endpoint:

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username": "admin", "password": "Bk@134"}'
```

You should receive:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "tokenType": "Bearer"
}
```

## Understanding the Fix

### ASP.NET Core Identity Password Hash Format

The `PasswordHasher<T>` generates hashes in this format:
```
{algorithm}{iteration-count}{salt}{subkey}
```

Example:
```
AQAAAAIAAYagAAAAEC4nYpIqaZzcgrJVXE7J15MW2kUN82f8sSuKmUYO/iLzJpjPwb1vgM0PCWRJ2t02eA==
```

Where:
- **Algorithm ID**: Encoded in the first few bytes (AQAAAAIAAYag)
- **Iteration Count**: Number of PBKDF2 iterations
- **Salt**: Random bytes used to prevent rainbow table attacks
- **Subkey**: The actual hash of the password

### Why This Matters

1. **Security**: Each password hash includes a unique salt, making them resistant to rainbow table attacks
2. **Verification**: When a user logs in, the same algorithm is applied to verify the password
3. **Consistency**: Both hashing and verification must use the same `PasswordHasher<T>` implementation

## Best Practices for Future Password Management

1. **Always use `PasswordHasher<AuthUser>.HashPassword()`** when creating or updating user passwords
2. **Never store plain-text passwords** in the database
3. **Use the `PasswordHashGenerator` utility** to generate hashes for new users
4. **Never manually edit password hashes** - use the hasher utility instead
5. **Store hashes as NVARCHAR(MAX)** in SQL Server to accommodate the full Base64-encoded hash

## Troubleshooting

### If the error persists after running the script:

1. **Verify the insertion was successful:**
   ```sql
   SELECT UserId, Username, Role, IsActive, 
		  SUBSTRING(PasswordHash, 1, 50) as 'HashStart' 
   FROM [dbo].[AuthUsers] 
   WHERE Username = 'admin';
   ```

2. **Check the database connection string** in `appsettings.json`:
   ```json
   "ConnectionStrings": {
	 "DefaultConnection": "Server=BK-DHAIRYA\\SQLEXPRESS;Database=EmployeeManagementDB;..."
   }
   ```

3. **Ensure the EmployeeManagementDB database exists** and is accessible

4. **Clear browser cache and cookies** if testing in a web browser

## Files Created

- `FixAuthUsersPassword.sql` - SQL script to fix the password hash
- `PasswordHashGenerator/PasswordHashGenerator.csproj` - Utility project for generating hashes
- `PasswordHashGenerator/Program.cs` - Program to generate password hashes

## References

- [Microsoft.AspNetCore.Identity.PasswordHasher](https://docs.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1)
- [PBKDF2 (Password-Based Key Derivation Function 2)](https://en.wikipedia.org/wiki/PBKDF2)
- [ASP.NET Core Identity Overview](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)
