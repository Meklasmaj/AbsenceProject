-- Tilføjer view og stored procedures til FravaerDB. Køres efter CreateDatabase.sql.
-- Ændrer ikke tabeller eller data og kan køres igen (CREATE OR ALTER).

USE FravaerDB;
GO

---------------------------------------------------------------------------
-- View
---------------------------------------------------------------------------

-- Elev sammen med klasse (INNER JOIN). Bruges af alle procedures, der læser elever,
-- så JOIN og kolonnenavne kun står ét sted
CREATE OR ALTER VIEW dbo.vStudent
AS
SELECT s.Student_PersonId AS StudentId, s.FirstName, s.LastName,
       c.SchoolClassId, c.Name AS ClassName, c.ClassYear
FROM dbo.STUDENT_PERSON s
JOIN dbo.SCHOOLCLASS c ON c.SchoolClassId = s.SchoolClassId;
GO

---------------------------------------------------------------------------
-- Stored procedures: læsning
---------------------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Student_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear
    FROM dbo.vStudent
    ORDER BY LastName, FirstName;
END
GO

-- Returnerer ingen rækker, hvis eleven ikke findes
CREATE OR ALTER PROCEDURE dbo.usp_Student_GetById
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear
    FROM dbo.vStudent
    WHERE StudentId = @StudentId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Student_GetByClassName
    @ClassName NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear
    FROM dbo.vStudent
    WHERE ClassName = @ClassName
    ORDER BY LastName, FirstName;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Student_SearchByName
    @SearchText NVARCHAR(101)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear
    FROM dbo.vStudent
    WHERE FirstName + N' ' + LastName LIKE N'%' + @SearchText + N'%'   -- % wildcard til LIKE
    ORDER BY FirstName, LastName;
END
GO

---------------------------------------------------------------------------
-- Stored procedures: ændringer
---------------------------------------------------------------------------

-- Add og Update er beregnet til importen fra Lectio
CREATE OR ALTER PROCEDURE dbo.usp_Student_Add
    @FirstName     NVARCHAR(50),
    @LastName      NVARCHAR(50),
    @SchoolClassId INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.STUDENT_PERSON (FirstName, LastName, SchoolClassId)
    VALUES (@FirstName, @LastName, @SchoolClassId);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Student_Update
    @StudentId     INT,
    @FirstName     NVARCHAR(50),
    @LastName      NVARCHAR(50),
    @SchoolClassId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.STUDENT_PERSON
    SET FirstName = @FirstName, LastName = @LastName, SchoolClassId = @SchoolClassId
    WHERE Student_PersonId = @StudentId;

    IF @@ROWCOUNT = 0
        THROW 50020, N'Eleven findes ikke.', 1;
END
GO

-- Først slettes de rækker i ATTENDANCE og STUDENT_PERSON_TEAM, der refererer til eleven.
-- Ellers vil ON DELETE NO ACTION afvise sletningen.
CREATE OR ALTER PROCEDURE dbo.usp_Student_Remove
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;   -- de tre DELETE behandles som én enhed: alt eller intet

        DELETE FROM dbo.ATTENDANCE          WHERE Student_PersonId = @StudentId;
        DELETE FROM dbo.STUDENT_PERSON_TEAM WHERE Student_PersonId = @StudentId;
        DELETE FROM dbo.STUDENT_PERSON      WHERE Student_PersonId = @StudentId;

        IF @@ROWCOUNT = 0    -- gælder kun den sidste DELETE
            THROW 50020, N'Eleven findes ikke.', 1;

        COMMIT TRANSACTION;  -- først nu er sletningen permanent
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;               -- send fejlen videre til C#
    END CATCH
END
GO
