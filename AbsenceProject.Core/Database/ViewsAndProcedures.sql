-- Tilføjer views og stored procedures til AbsenceDB. Køres efter CreateDatabase.sql.

USE AbsenceDB;
GO

-- Sletter mentor-view og -procedures fra en tidligere version af scriptet. De bruger en kolonne, der ikke findes mere
DROP PROCEDURE IF EXISTS dbo.usp_Student_GetForMentor, dbo.usp_Attendance_GetForMentor;
DROP VIEW IF EXISTS dbo.vMentorStudent;
GO

---------------------------------------------------------------------------
-- Views
---------------------------------------------------------------------------

-- Elev sammen med klasse og uddannelse (INNER JOIN). Bruges af alle procedures, der læser elever,
-- så JOIN og kolonnenavne kun står ét sted
CREATE OR ALTER VIEW dbo.vStudent
AS
SELECT s.Student_PersonId AS StudentId, s.FirstName, s.LastName,
       c.SchoolClassId, c.Name AS ClassName, c.ClassYear,
       e.EducationId, e.Type AS EducationType, e.StartDate AS EducationStartDate, e.EndDate AS EducationEndDate
FROM dbo.STUDENT_PERSON s
JOIN dbo.SCHOOLCLASS c ON c.SchoolClassId = s.SchoolClassId
JOIN dbo.EDUCATION e ON e.EducationId = c.EducationId ;
GO

-- Kun elever i de klasser, som den indloggede medarbejder er studievejleder for.
-- SUSER_SNAME() er navnet på det login, der kører forespørgslen, så hver studievejleder ser forskellige rækker
CREATE OR ALTER VIEW dbo.vCounselorStudent
AS
SELECT s.StudentId, s.FirstName, s.LastName, s.SchoolClassId, s.ClassName, s.ClassYear,
       s.EducationId, s.EducationType, s.EducationStartDate, s.EducationEndDate
FROM dbo.vStudent s
JOIN dbo.EMPLOYEE_PERSON_SCHOOLCLASS ec ON ec.SchoolClassId = s.SchoolClassId
JOIN dbo.EMPLOYEE_PERSON e ON e.Employee_PersonId = ec.Employee_PersonId
WHERE e.LoginName = SUSER_SNAME();
GO

---------------------------------------------------------------------------
-- Stored procedures: læsning
---------------------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Student_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear, EducationId,
    EducationType, EducationStartDate, EducationEndDate
    FROM dbo.vStudent -- Bruger student-view som kilde
    ORDER BY LastName, FirstName;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Student_GetById -- Returnerer ingen rækker, hvis eleven ikke findes
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear, EducationId,
    EducationType, EducationStartDate, EducationEndDate
    FROM dbo.vStudent
    WHERE StudentId = @StudentId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Student_GetByClassName
    @ClassName NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear, EducationId,
    EducationType, EducationStartDate, EducationEndDate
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

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear, EducationId,
    EducationType, EducationStartDate, EducationEndDate
    FROM dbo.vStudent
    WHERE FirstName + N' ' + LastName LIKE N'%' + @SearchText + N'%'   -- % wildcard til LIKE
    ORDER BY FirstName, LastName;
END
GO

-- Ingen parameter: viewet finder selv den indloggede studievejleders elever, så man ikke kan bede om andre elever
CREATE OR ALTER PROCEDURE dbo.usp_Student_GetForCounselor
AS
BEGIN
    SET NOCOUNT ON;

    SELECT StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear, EducationId,
    EducationType, EducationStartDate, EducationEndDate
    FROM dbo.vCounselorStudent
    ORDER BY LastName, FirstName;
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

CREATE OR ALTER PROCEDURE dbo.usp_Student_Remove
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;   -- de tre DELETE behandles som én enhed: alt eller intet

        DELETE FROM dbo.ATTENDANCE          WHERE Student_PersonId = @StudentId; -- Først slettes de rækker i ATTENDANCE og STUDENT_PERSON_TEAM, der refererer til eleven.
        DELETE FROM dbo.STUDENT_PERSON_TEAM WHERE Student_PersonId = @StudentId; -- Ellers vil ON DELETE NO ACTION afvise sletningen.
        DELETE FROM dbo.STUDENT_PERSON      WHERE Student_PersonId = @StudentId;

        IF @@ROWCOUNT = 0    -- gælder kun den sidste DELETE
            THROW 50020, N'Eleven findes ikke.', 1; -- 50020 er en selvvalgt fejlkode, i tilfælde af at vi vil bruge den i C#. (Tal under 50000 er reserveret af SQL)

        COMMIT TRANSACTION;  -- først nu er sletningen permanent
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;               -- send fejlen videre til C#
    END CATCH
END
GO

---------------------------------------------------------------------------
-- Fremmøde: view
---------------------------------------------------------------------------

-- Fremmøde sammen med elev, klasse, uddannelse, lektion, hold og fraværstype.
-- LEFT JOIN på ABSENCETYPE, fordi AbsenceTypeId kan være NULL. Med INNER JOIN ville de rækker mangle
CREATE OR ALTER VIEW dbo.vAttendance
AS
SELECT a.AttendanceId, a.Status, a.AbsenceRate,
       s.StudentId, s.FirstName, s.LastName, s.SchoolClassId, s.ClassName, s.ClassYear,
       s.EducationId, s.EducationType, s.EducationStartDate, s.EducationEndDate,
       l.LessonId, l.Date, l.StartTime, l.EndTime, l.LessonNumber,
       t.TeamId, t.Name AS TeamName, t.Year AS TeamYear,
       ty.AbsenceTypeId, ty.Name AS AbsenceTypeName, ty.Included
FROM dbo.ATTENDANCE a
JOIN dbo.vStudent s ON s.StudentId = a.Student_PersonId
JOIN dbo.LESSON l ON l.LessonId = a.LessonId
JOIN dbo.TEAM t ON t.TeamId = l.TeamId
LEFT JOIN dbo.ABSENCETYPE ty ON ty.AbsenceTypeId = a.AbsenceTypeId;
GO

---------------------------------------------------------------------------
-- Fremmøde: læsning
---------------------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Attendance_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AttendanceId, Status, AbsenceRate,
           StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear,
           EducationId, EducationType, EducationStartDate, EducationEndDate,
           LessonId, Date, StartTime, EndTime, LessonNumber,
           TeamId, TeamName, TeamYear,
           AbsenceTypeId, AbsenceTypeName, Included
    FROM dbo.vAttendance -- Bruger attendance-view som kilde
    ORDER BY Date, LessonNumber, LastName, FirstName;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Attendance_GetById -- Returnerer ingen rækker, hvis fremmødet ikke findes
    @AttendanceId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AttendanceId, Status, AbsenceRate,
           StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear,
           EducationId, EducationType, EducationStartDate, EducationEndDate,
           LessonId, Date, StartTime, EndTime, LessonNumber,
           TeamId, TeamName, TeamYear,
           AbsenceTypeId, AbsenceTypeName, Included
    FROM dbo.vAttendance
    WHERE AttendanceId = @AttendanceId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Attendance_GetByStudentId
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AttendanceId, Status, AbsenceRate,
           StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear,
           EducationId, EducationType, EducationStartDate, EducationEndDate,
           LessonId, Date, StartTime, EndTime, LessonNumber,
           TeamId, TeamName, TeamYear,
           AbsenceTypeId, AbsenceTypeName, Included
    FROM dbo.vAttendance
    WHERE StudentId = @StudentId
    ORDER BY Date, LessonNumber;
END
GO

-- Fremmøde for elever i de klasser, som den indloggede medarbejder er studievejleder for
CREATE OR ALTER PROCEDURE dbo.usp_Attendance_GetForCounselor
AS
BEGIN
    SET NOCOUNT ON;

    SELECT AttendanceId, Status, AbsenceRate,
           StudentId, FirstName, LastName, SchoolClassId, ClassName, ClassYear,
           EducationId, EducationType, EducationStartDate, EducationEndDate,
           LessonId, Date, StartTime, EndTime, LessonNumber,
           TeamId, TeamName, TeamYear,
           AbsenceTypeId, AbsenceTypeName, Included
    FROM dbo.vAttendance
    WHERE StudentId IN (SELECT StudentId FROM dbo.vCounselorStudent)
    ORDER BY Date, LessonNumber, LastName, FirstName;
END
GO

---------------------------------------------------------------------------
-- Fremmøde: ændringer
---------------------------------------------------------------------------

CREATE OR ALTER PROCEDURE dbo.usp_Attendance_Add
    @StudentId      INT,
    @LessonId       INT,
    @Status         NVARCHAR(20),
    @AbsenceRate    DECIMAL(3,2),
    @AbsenceTypeId  INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ATTENDANCE (Student_PersonId, LessonId, Status, AbsenceRate, AbsenceTypeId)
    VALUES (@StudentId, @LessonId, @Status, @AbsenceRate, @AbsenceTypeId);
END
GO

-- Elev og lektion kan ikke ændres, fordi de afgør, hvilket fremmøde rækken handler om
CREATE OR ALTER PROCEDURE dbo.usp_Attendance_Update
    @AttendanceId   INT,
    @Status         NVARCHAR(20),
    @AbsenceRate    DECIMAL(3,2),
    @AbsenceTypeId  INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ATTENDANCE
    SET Status = @Status, AbsenceRate = @AbsenceRate, AbsenceTypeId = @AbsenceTypeId
    WHERE AttendanceId = @AttendanceId;

    IF @@ROWCOUNT = 0
        THROW 50040, N'Fremmødet findes ikke.', 1;
END
GO

-- Ingen transaktion, fordi der kun er én DELETE, og ingen andre tabeller refererer til ATTENDANCE
CREATE OR ALTER PROCEDURE dbo.usp_Attendance_Remove
    @AttendanceId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.ATTENDANCE WHERE AttendanceId = @AttendanceId;

    IF @@ROWCOUNT = 0
        THROW 50040, N'Fremmødet findes ikke.', 1;
END
GO

---------------------------------------------------------------------------
-- Den indloggede medarbejder
---------------------------------------------------------------------------

-- Den medarbejder, hvis LoginName er det login, der kører proceduren. Ingen parameter, så man ikke kan
-- hente andre medarbejdere. Returnerer ingen rækker, hvis loginet ikke er en medarbejder, fx en Windows-bruger
CREATE OR ALTER PROCEDURE dbo.usp_Employee_GetCurrent
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Employee_PersonId AS EmployeeId, FirstName, LastName
    FROM dbo.EMPLOYEE_PERSON
    WHERE LoginName = SUSER_SNAME();
END
GO
