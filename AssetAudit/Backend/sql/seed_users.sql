/* ============================================================
   Seed UserPasswords with every employee from UserLogins,
   WITHOUT copying any plaintext password.
   Each row gets an empty PasswordHash = "not set", so the user
   is forced to create a password on first login.
   Safe to re-run (NOT EXISTS guard skips users already seeded).
   ============================================================ */
USE ASSET_DB;
GO

INSERT INTO dbo.UserPasswords (Scope, LoginId, PasswordHash, Algo, IsActive, CreatedOn)
SELECT DISTINCT
       'EMP',
       LTRIM(RTRIM(u.EmpCode)),
       '',                       -- empty = password not set yet
       'PBKDF2-SHA256',
       1,
       GETDATE()
FROM dbo.UserLogins u
WHERE u.EmpCode IS NOT NULL
  AND LTRIM(RTRIM(u.EmpCode)) <> ''
  AND NOT EXISTS (
        SELECT 1 FROM dbo.UserPasswords p
        WHERE p.Scope = 'EMP'
          AND LTRIM(RTRIM(p.LoginId)) = LTRIM(RTRIM(u.EmpCode))
      );
GO

-- How many are still waiting to set a password:
SELECT COUNT(*) AS UsersPendingReset
FROM dbo.UserPasswords
WHERE Scope = 'EMP' AND (PasswordHash IS NULL OR PasswordHash NOT LIKE 'PBKDF2$%');
GO
