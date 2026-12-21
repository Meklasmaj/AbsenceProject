-- KUN TIL DEMO: opretter login og user til studievejleder i testdata.
-- Køres efter Roles.sql.
--
-- Kræver, at SQL Serveren tillader SQL-logins ("SQL Server and Windows Authentication mode").
-- Ellers kan loginet oprettes, men ikke bruges til at logge ind.

USE AbsenceDB;
GO

---------------------------------------------------------------------------
-- Login (server-niveau): navn og password, som man logger ind med
---------------------------------------------------------------------------

-- Logins slettes ikke, når tabellerne slettes, så det oprettes kun, hvis det ikke findes i forvejen.
-- Loginnavnet skal være det samme som LoginName i EMPLOYEE_PERSON.
-- CHECK_POLICY = ON: passwordet skal opfylde Windows' krav til passwords
IF SUSER_ID(N'login_line') IS NULL     -- studievejleder
    CREATE LOGIN login_line WITH PASSWORD = N'Demo-Line-2026!', CHECK_POLICY = ON, DEFAULT_DATABASE = AbsenceDB;
GO

---------------------------------------------------------------------------
-- User (database-niveau): giver loginet adgang til AbsenceDB
---------------------------------------------------------------------------

IF DATABASE_PRINCIPAL_ID(N'line') IS NULL
    CREATE USER line FOR LOGIN login_line;
GO

-- Rettighederne kommer fra rollen og ikke fra den enkelte user
ALTER ROLE role_advisor ADD MEMBER line;
GO
