-- Opretter mentor-rollen og giver den rettigheder i AbsenceDB. Køres efter ViewsAndProcedures.sql.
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
-- Mentor: elever, man er mentor for
---------------------------------------------------------------------------

IF DATABASE_PRINCIPAL_ID(N'rolle_mentor') IS NULL
    CREATE ROLE rolle_mentor;
GO

GRANT EXECUTE ON dbo.usp_Student_GetForMentor TO rolle_mentor;
GRANT EXECUTE ON dbo.usp_Attendance_GetForMentor TO rolle_mentor;
GRANT EXECUTE ON dbo.usp_Employee_GetCurrent TO rolle_mentor;   -- så programmet kan vise, hvem der er logget ind
GO
