-- Opretter studievejleder-rollen og giver den rettigheder i AbsenceDB. Køres efter ViewsAndProcedures.sql.
-- Logins og users til de enkelte medarbejdere oprettes ikke her, men af en administrator.
--
-- Rollen får kun lov til at køre sine egne procedures og ingen rettigheder til tabeller eller views.
-- Procedurerne kan alligevel læse dem, fordi de og tabellerne har samme ejer (dbo) (ownership chaining).
--
-- Rollen oprettes kun, hvis den ikke findes i forvejen. CreateDatabase.sql sletter kun tabellerne,
-- ikke databasen, så rollen findes stadig, når scriptet køres igen.

USE AbsenceDB;
GO

---------------------------------------------------------------------------
-- Sletter mentor-rollen fra en tidligere version af scriptet
---------------------------------------------------------------------------

-- En rolle kan ikke slettes, så længe den har medlemmer
IF DATABASE_PRINCIPAL_ID(N'rolle_mentor') IS NOT NULL
BEGIN
    IF DATABASE_PRINCIPAL_ID(N'hanne') IS NOT NULL
        ALTER ROLE rolle_mentor DROP MEMBER hanne;
    DROP ROLE rolle_mentor;
END
GO

---------------------------------------------------------------------------
-- Studievejleder: elever i de klasser, man er studievejleder for
---------------------------------------------------------------------------

IF DATABASE_PRINCIPAL_ID(N'rolle_studievejleder') IS NULL
    CREATE ROLE rolle_studievejleder;
GO

-- Kun læse-procedures. De bruger vVisibleStudent, så studievejlederen kun ser eleverne i sine egne klasser.
-- Add, Update og Remove til importen fra Lectio får rollen ikke lov til at køre
GRANT EXECUTE ON dbo.usp_Student_GetAll TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Student_GetById TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Student_GetByClassName TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Student_SearchByName TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Attendance_GetAll TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Attendance_GetById TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Attendance_GetByStudentId TO rolle_studievejleder;
GRANT EXECUTE ON dbo.usp_Employee_GetCurrent TO rolle_studievejleder;   -- så programmet kan vise, hvem der er logget ind
GO
