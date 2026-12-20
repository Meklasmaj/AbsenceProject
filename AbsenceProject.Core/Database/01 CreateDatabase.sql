-- Opretter AbsenceDB med tabeller, constraints og opdigtede testdata.

---------------------------------------------------------------------------
-- Database med dansk collation
---------------------------------------------------------------------------

-- Opret database hvis den ikke findes i forvejen.
-- Danish_Norwegian_CI_AS sorterer tekst efter det danske alfabet: Æ, Ø og Å kommer efter Z, og "Aa"
-- sorteres som "Å". CI = skelner ikke mellem store og små bogstaver, AS = skelner mellem accenter (fx "e" og "é").
IF DB_ID('AbsenceDB') IS NULL
    CREATE DATABASE AbsenceDB COLLATE Danish_Norwegian_CI_AS;
GO

USE AbsenceDB;
GO

-- Slet evt. eksisterende tabeller i databasen, da scriptet fejler, hvis en tabel findes i forvejen. Slettes i omvendt rækkefølge af fremmednøglerne
DROP TABLE IF EXISTS dbo.ATTENDANCE;
DROP TABLE IF EXISTS dbo.ABSENCETYPE;
DROP TABLE IF EXISTS dbo.LESSON;
DROP TABLE IF EXISTS dbo.STUDENT_PERSON_TEAM;
DROP TABLE IF EXISTS dbo.TEAM;
DROP TABLE IF EXISTS dbo.STUDENT_PERSON;
DROP TABLE IF EXISTS dbo.EMPLOYEE_PERSON_SCHOOLCLASS;
DROP TABLE IF EXISTS dbo.EMPLOYEE_PERSON;
DROP TABLE IF EXISTS dbo.SCHOOLCLASS;
DROP TABLE IF EXISTS dbo.EDUCATION;
GO

---------------------------------------------------------------------------
-- Tabeller
---------------------------------------------------------------------------

CREATE TABLE dbo.EDUCATION (                    -- Uddannelse
    EducationId    INT IDENTITY(1,1) NOT NULL,
    Type             NVARCHAR(10) NOT NULL,       -- fx "STX"
    StartDate        DATE NOT NULL,
    EndDate          DATE NOT NULL,
    CONSTRAINT PK_Education PRIMARY KEY (EducationId),
    CONSTRAINT UQ_Education_Type_StartDate UNIQUE (Type, StartDate)
);

CREATE TABLE dbo.SCHOOLCLASS (                    -- Klasse
    SchoolClassId    INT IDENTITY(1,1) NOT NULL,
    EducationId      INT NOT NULL,
    Name             NVARCHAR(10) NOT NULL,       -- fx "1.a"
    ClassYear        INT NOT NULL,                -- årgang
    CONSTRAINT PK_SchoolClass PRIMARY KEY (SchoolClassId),
    CONSTRAINT FK_SchoolClass_Education FOREIGN KEY (EducationId)
        REFERENCES dbo.EDUCATION (EducationId),
    CONSTRAINT UQ_SchoolClass_Name_ClassYear UNIQUE (Name, ClassYear)   -- kun én "1.a" pr. årgang
);

CREATE TABLE dbo.EMPLOYEE_PERSON (                -- Medarbejder (Person)
    Employee_PersonId INT IDENTITY(1,1) NOT NULL,
    FirstName        NVARCHAR(50) NOT NULL,
    LastName         NVARCHAR(50) NOT NULL,
    LoginName        NVARCHAR(128) NOT NULL,      -- SQL Servers loginnavn, fx "login_line". 128 tegn er det længste, et login kan være
    CONSTRAINT PK_EmployeePerson PRIMARY KEY (Employee_PersonId),
    CONSTRAINT UQ_EmployeePerson_LoginName UNIQUE (LoginName)   -- et login hører kun til én medarbejder
);

CREATE TABLE dbo.EMPLOYEE_PERSON_SCHOOLCLASS (    -- Medarbejder "er studievejleder for" Klasse (mange-til-mange)
    Employee_PersonId INT NOT NULL,
    SchoolClassId    INT NOT NULL,
    CONSTRAINT PK_EmployeePersonSchoolClass PRIMARY KEY (Employee_PersonId, SchoolClassId),
    CONSTRAINT FK_EmployeePersonSchoolClass_EmployeePerson FOREIGN KEY (Employee_PersonId)
        REFERENCES dbo.EMPLOYEE_PERSON (Employee_PersonId),
    CONSTRAINT FK_EmployeePersonSchoolClass_SchoolClass FOREIGN KEY (SchoolClassId)
        REFERENCES dbo.SCHOOLCLASS (SchoolClassId)
);

CREATE TABLE dbo.STUDENT_PERSON (                 -- Elev (Person)
    Student_PersonId INT IDENTITY(1,1) NOT NULL,
    FirstName        NVARCHAR(50) NOT NULL,
    LastName         NVARCHAR(50) NOT NULL,
    SchoolClassId    INT NOT NULL,
    CONSTRAINT PK_StudentPerson PRIMARY KEY (Student_PersonId),
    CONSTRAINT FK_StudentPerson_SchoolClass FOREIGN KEY (SchoolClassId)
        REFERENCES dbo.SCHOOLCLASS (SchoolClassId)
    -- Ingen UNIQUE på navnet: to elever kan hedde det samme
);

CREATE TABLE dbo.TEAM (                           -- Hold
    TeamId           INT IDENTITY(1,1) NOT NULL,
    Name             NVARCHAR(50) NOT NULL,       -- fx "Dansk A"
    Year             INT NOT NULL,
    CONSTRAINT PK_Team PRIMARY KEY (TeamId),
    CONSTRAINT UQ_Team_Name_Year UNIQUE (Name, Year)
);

CREATE TABLE dbo.STUDENT_PERSON_TEAM (            -- Elev "går på" Hold (mange-til-mange)
    Student_PersonId INT NOT NULL,
    TeamId           INT NOT NULL,
    CONSTRAINT PK_StudentPersonTeam PRIMARY KEY (Student_PersonId, TeamId),
    CONSTRAINT FK_StudentPersonTeam_StudentPerson FOREIGN KEY (Student_PersonId)
        REFERENCES dbo.STUDENT_PERSON (Student_PersonId),
    CONSTRAINT FK_StudentPersonTeam_Team FOREIGN KEY (TeamId)
        REFERENCES dbo.TEAM (TeamId)
);

CREATE TABLE dbo.LESSON (                         -- Lektion
    LessonId         INT IDENTITY(1,1) NOT NULL,
    TeamId           INT NOT NULL,
    Date             DATE NOT NULL,
    StartTime        TIME(0) NOT NULL,
    EndTime          TIME(0) NOT NULL,
    LessonNumber     INT NOT NULL,                -- lektionens nummer på dagen (1-4)
    CONSTRAINT PK_Lesson PRIMARY KEY (LessonId),
    CONSTRAINT FK_Lesson_Team FOREIGN KEY (TeamId) REFERENCES dbo.TEAM (TeamId),
    CONSTRAINT UQ_Lesson_Team_Date_Number UNIQUE (TeamId, Date, LessonNumber)  -- kun én lektion pr. tidspunkt
);

CREATE TABLE dbo.ABSENCETYPE (                    -- Fraværstype
    AbsenceTypeId    INT IDENTITY(1,1) NOT NULL,
    Name             NVARCHAR(50) NOT NULL,
    Included         BIT NOT NULL,                -- tæller typen med i fraværet?
    CONSTRAINT PK_AbsenceType PRIMARY KEY (AbsenceTypeId),
    CONSTRAINT UQ_AbsenceType_Name UNIQUE (Name)
);

CREATE TABLE dbo.ATTENDANCE (                     -- Fremmøde
    AttendanceId     INT IDENTITY(1,1) NOT NULL,
    Student_PersonId INT NOT NULL,
    LessonId         INT NOT NULL,
    Status           NVARCHAR(20) NOT NULL,
    AbsenceRate      DECIMAL(3,2) NULL,           -- fravær som andel af lektionen: 0.5 eller 1
    AbsenceTypeId    INT NULL,                    -- NULL = ingen årsag registreret (tæller stadig med)
    CONSTRAINT PK_Attendance PRIMARY KEY (AttendanceId),
    CONSTRAINT FK_Attendance_StudentPerson FOREIGN KEY (Student_PersonId)
        REFERENCES dbo.STUDENT_PERSON (Student_PersonId),
    CONSTRAINT FK_Attendance_Lesson FOREIGN KEY (LessonId)
        REFERENCES dbo.LESSON (LessonId),
    CONSTRAINT FK_Attendance_AbsenceType FOREIGN KEY (AbsenceTypeId)
        REFERENCES dbo.ABSENCETYPE (AbsenceTypeId),
    CONSTRAINT UQ_Attendance_StudentPerson_Lesson UNIQUE (Student_PersonId, LessonId),
    CONSTRAINT CK_Attendance_StatusValue CHECK (Status IN ('Present', 'Absent')),
    CONSTRAINT CK_Attendance_AbsenceRate CHECK (AbsenceRate IN (0.5, 1)),
    -- Til stede: hverken AbsenceRate eller AbsenceTypeId. Fraværende: AbsenceRate skal udfyldes.
    CONSTRAINT CK_Attendance_Status CHECK (
        (Status = 'Present' AND AbsenceRate IS NULL AND AbsenceTypeId IS NULL)
     OR (Status = 'Absent'  AND AbsenceRate IS NOT NULL)
    )
);

-- Indeksering af nøgler øger hastigheden på opslag i databasen, og vi vil derfor gerne have indekseret Student_PersonId og LessonId,
-- da de er vigtige søgeparametre og Attendance kan komme til at indeholde mange rækker.
-- Fremmednøgler får ikke automatisk et indeks, men primærnøgler og UNIQUE-constraints gør.
-- UNIQUE (Student_PersonId, LessonId) indekserer først Student_PersonId og for hvert Student_PersonId sorteres LessonId.
-- Indekseringen kan derfor ikke bruges til at slå op på lektion alene, og vi giver derfor LessonId sit eget indeks.
-- Det bruges til fravær pr. hold, fremmøde for én lektion og til kontrol af fremmednøglen, når en lektion slettes.

CREATE INDEX IX_Attendance_LessonId ON dbo.ATTENDANCE (LessonId);
GO

-- Alle fremmednøgler bruger standarden ON DELETE NO ACTION: en række kan ikke slettes, så længe andre
-- rækker refererer til den, så fraværshistorik kan ikke forsvinde ved et uheld.

---------------------------------------------------------------------------
-- Faste testdata
---------------------------------------------------------------------------

INSERT INTO dbo.EDUCATION (Type, StartDate, EndDate) VALUES
(N'STX', '2026-08-17', '2029-06-30');   -- EducationId 1

INSERT INTO dbo.SCHOOLCLASS (EducationId, Name, ClassYear) VALUES
(1, N'1.a', 2026), (1, N'1.b', 2026), (1, N'1.c', 2026);

INSERT INTO dbo.STUDENT_PERSON (FirstName, LastName, SchoolClassId) VALUES
(N'Anna',    N'Jensen',      1),
(N'Mads',    N'Hansen',      1),
(N'Sofie',   N'Nielsen',     1),
(N'Oliver',  N'Ørsted',      1),
(N'Emma',    N'Andersen',    2),
(N'Lucas',   N'Christensen', 2),
(N'Freja',   N'Larsen',      2),
(N'Noah',    N'Sørensen',    2),
(N'Ida',     N'Rasmussen',   3),
(N'William', N'Jørgensen',   3),
(N'Clara',   N'Aagaard',     3),
(N'Victor',  N'Madsen',      3);

-- LoginName skal være det samme som navnet på medarbejderens login på serveren (SUSER_SNAME())
INSERT INTO dbo.EMPLOYEE_PERSON (FirstName, LastName, LoginName) VALUES
(N'Line', N'Christensen', N'login_line');   -- Employee_PersonId 1, studievejleder

-- Line er studievejleder for 1.a og 1.b. 1.c har ingen studievejleder i testdata
INSERT INTO dbo.EMPLOYEE_PERSON_SCHOOLCLASS (Employee_PersonId, SchoolClassId) VALUES
(1, 1), (1, 2);

INSERT INTO dbo.ABSENCETYPE (Name, Included) VALUES
(N'Sygdom',                   1),
(N'Private forhold',          1),
(N'Skolerelateret aktivitet', 0);

-- Fire fag med tre hold hver. TeamId bliver 1-12 i samme rækkefølge som her
INSERT INTO dbo.TEAM (Name, Year) VALUES
(N'Dansk A',     2026), (N'Dansk B',     2026), (N'Dansk C',     2026),   -- TeamId 1, 2, 3
(N'Matematik A', 2026), (N'Matematik B', 2026), (N'Matematik C', 2026),   -- TeamId 4, 5, 6
(N'Engelsk A',   2026), (N'Engelsk B',   2026), (N'Engelsk C',   2026),   -- TeamId 7, 8, 9
(N'Historie A',  2026), (N'Historie B',  2026), (N'Historie C',  2026);   -- TeamId 10, 11, 12

-- Hver elev går på ét hold i hvert fag. Elever fra samme klasse kan gå på forskellige hold, fx Dansk A og Dansk B.
-- Rækkefølge på hver linje: dansk, matematik, engelsk, historie
INSERT INTO dbo.STUDENT_PERSON_TEAM (Student_PersonId, TeamId) VALUES
(1, 1), (1, 4), (1, 8), (1, 12),       -- Anna: A, A, B, C
(2, 1), (2, 5), (2, 9), (2, 10),       -- Mads: A, B, C, A
(3, 2), (3, 6), (3, 7), (3, 11),       -- Sofie: B, C, A, B
(4, 3), (4, 5), (4, 7), (4, 11),       -- Oliver: C, B, A, B
(5, 1), (5, 6), (5, 8), (5, 10),       -- Emma: A, C, B, A
(6, 2), (6, 4), (6, 9), (6, 10),       -- Lucas: B, A, C, A
(7, 2), (7, 5), (7, 7), (7, 12),       -- Freja: B, B, A, C
(8, 3), (8, 4), (8, 8), (8, 11),       -- Noah: C, A, B, B
(9, 1), (9, 5), (9, 9), (9, 12),       -- Ida: A, B, C, C
(10, 2), (10, 6), (10, 7), (10, 11),   -- William: B, C, A, B
(11, 3), (11, 4), (11, 8), (11, 10),   -- Clara: C, A, B, A
(12, 3), (12, 6), (12, 9), (12, 12);   -- Victor: C, C, C, C
GO

---------------------------------------------------------------------------
-- Lektioner: 4 lektioner hver hverdag i fire uger, fra 23. november til 18. december 2026
---------------------------------------------------------------------------

-- Den første uge. Hver linje er ét tidspunkt, hvor A-, B- og C-holdet i samme fag har lektion.
-- Holdene i et fag ligger samtidig, så en elev aldrig har to lektioner på samme tid, uanset hvilke hold eleven går på
INSERT INTO dbo.LESSON (TeamId, Date, StartTime, EndTime, LessonNumber) VALUES
-- Mandag
(1, '2026-11-23', '08:15', '09:45', 1), (2, '2026-11-23', '08:15', '09:45', 1), (3, '2026-11-23', '08:15', '09:45', 1),
(4, '2026-11-23', '10:00', '11:30', 2), (5, '2026-11-23', '10:00', '11:30', 2), (6, '2026-11-23', '10:00', '11:30', 2),
(7, '2026-11-23', '12:00', '13:30', 3), (8, '2026-11-23', '12:00', '13:30', 3), (9, '2026-11-23', '12:00', '13:30', 3),
(10, '2026-11-23', '13:45', '15:15', 4), (11, '2026-11-23', '13:45', '15:15', 4), (12, '2026-11-23', '13:45', '15:15', 4),
-- Tirsdag
(4, '2026-11-24', '08:15', '09:45', 1), (5, '2026-11-24', '08:15', '09:45', 1), (6, '2026-11-24', '08:15', '09:45', 1),
(7, '2026-11-24', '10:00', '11:30', 2), (8, '2026-11-24', '10:00', '11:30', 2), (9, '2026-11-24', '10:00', '11:30', 2),
(10, '2026-11-24', '12:00', '13:30', 3), (11, '2026-11-24', '12:00', '13:30', 3), (12, '2026-11-24', '12:00', '13:30', 3),
(1, '2026-11-24', '13:45', '15:15', 4), (2, '2026-11-24', '13:45', '15:15', 4), (3, '2026-11-24', '13:45', '15:15', 4),
-- Onsdag
(7, '2026-11-25', '08:15', '09:45', 1), (8, '2026-11-25', '08:15', '09:45', 1), (9, '2026-11-25', '08:15', '09:45', 1),
(10, '2026-11-25', '10:00', '11:30', 2), (11, '2026-11-25', '10:00', '11:30', 2), (12, '2026-11-25', '10:00', '11:30', 2),
(1, '2026-11-25', '12:00', '13:30', 3), (2, '2026-11-25', '12:00', '13:30', 3), (3, '2026-11-25', '12:00', '13:30', 3),
(4, '2026-11-25', '13:45', '15:15', 4), (5, '2026-11-25', '13:45', '15:15', 4), (6, '2026-11-25', '13:45', '15:15', 4),
-- Torsdag
(10, '2026-11-26', '08:15', '09:45', 1), (11, '2026-11-26', '08:15', '09:45', 1), (12, '2026-11-26', '08:15', '09:45', 1),
(1, '2026-11-26', '10:00', '11:30', 2), (2, '2026-11-26', '10:00', '11:30', 2), (3, '2026-11-26', '10:00', '11:30', 2),
(4, '2026-11-26', '12:00', '13:30', 3), (5, '2026-11-26', '12:00', '13:30', 3), (6, '2026-11-26', '12:00', '13:30', 3),
(7, '2026-11-26', '13:45', '15:15', 4), (8, '2026-11-26', '13:45', '15:15', 4), (9, '2026-11-26', '13:45', '15:15', 4),
-- Fredag
(1, '2026-11-27', '08:15', '09:45', 1), (2, '2026-11-27', '08:15', '09:45', 1), (3, '2026-11-27', '08:15', '09:45', 1),
(7, '2026-11-27', '10:00', '11:30', 2), (8, '2026-11-27', '10:00', '11:30', 2), (9, '2026-11-27', '10:00', '11:30', 2),
(4, '2026-11-27', '12:00', '13:30', 3), (5, '2026-11-27', '12:00', '13:30', 3), (6, '2026-11-27', '12:00', '13:30', 3),
(10, '2026-11-27', '13:45', '15:15', 4), (11, '2026-11-27', '13:45', '15:15', 4), (12, '2026-11-27', '13:45', '15:15', 4);

-- De næste tre uger har samme skema:
-- SELECT vælger alle rækker fra den første uge (WHERE Date <= '2026-11-27')
-- og DATEADD(DAY, 7, Date) lægger 7, 14 og 21 dage til datoerne.
INSERT INTO dbo.LESSON (TeamId, Date, StartTime, EndTime, LessonNumber)
SELECT TeamId, DATEADD(DAY, 7, Date), StartTime, EndTime, LessonNumber
FROM dbo.LESSON
WHERE Date <= '2026-11-27';

INSERT INTO dbo.LESSON (TeamId, Date, StartTime, EndTime, LessonNumber)
SELECT TeamId, DATEADD(DAY, 14, Date), StartTime, EndTime, LessonNumber
FROM dbo.LESSON
WHERE Date <= '2026-11-27';

INSERT INTO dbo.LESSON (TeamId, Date, StartTime, EndTime, LessonNumber)
SELECT TeamId, DATEADD(DAY, 21, Date), StartTime, EndTime, LessonNumber
FROM dbo.LESSON
WHERE Date <= '2026-11-27';
GO

---------------------------------------------------------------------------
-- Fremmøde: én række pr. elev pr. lektion på elevens hold
---------------------------------------------------------------------------

-- Først registreres alle elever som til stede i alle deres lektioner
INSERT INTO dbo.ATTENDANCE (Student_PersonId, LessonId, Status)
SELECT spt.Student_PersonId, l.LessonId, 'Present'
FROM dbo.STUDENT_PERSON_TEAM spt
JOIN dbo.LESSON l ON l.TeamId = spt.TeamId;

-- Derefter rettes udvalgte rækker til fravær.
-- AbsenceTypeId: 1 = Sygdom, 2 = Private forhold, 3 = Skolerelateret aktivitet, NULL = ingen årsag registreret

-- Anna: syg en hel dag
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 1, AbsenceTypeId = 1
WHERE Student_PersonId = 1
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON WHERE Date = '2026-11-30');

-- Mads: syg to dage
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 1, AbsenceTypeId = 1
WHERE Student_PersonId = 2
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON WHERE Date IN ('2026-12-09', '2026-12-10'));

-- Oliver: kommer for sent til første lektion hver mandag (halv lektion, ingen årsag)
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 0.5, AbsenceTypeId = NULL
WHERE Student_PersonId = 4
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON
                   WHERE LessonNumber = 1
                     AND Date IN ('2026-11-23', '2026-11-30', '2026-12-07', '2026-12-14'));

-- Oliver: mangler i de to sidste lektioner hver fredag (ingen årsag)
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 1, AbsenceTypeId = NULL
WHERE Student_PersonId = 4
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON
                   WHERE LessonNumber IN (3, 4)
                     AND Date IN ('2026-11-27', '2026-12-04', '2026-12-11', '2026-12-18'));

-- Emma: fri en hel dag af private grunde
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 1, AbsenceTypeId = 2
WHERE Student_PersonId = 5
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON WHERE Date = '2026-12-04');

-- Noah: syg en hel uge
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 1, AbsenceTypeId = 1
WHERE Student_PersonId = 8
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON WHERE Date BETWEEN '2026-12-07' AND '2026-12-11');

-- William: går midt i sidste lektion en enkelt dag af private grunde (halv lektion)
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 0.5, AbsenceTypeId = 2
WHERE Student_PersonId = 10
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON WHERE Date = '2026-12-01' AND LessonNumber = 4);

-- Hele 1.c: på ekskursion en hel dag (tæller ikke med i fraværet)
UPDATE dbo.ATTENDANCE SET Status = 'Absent', AbsenceRate = 1, AbsenceTypeId = 3
WHERE Student_PersonId IN (9, 10, 11, 12)
  AND LessonId IN (SELECT LessonId FROM dbo.LESSON WHERE Date = '2026-12-17');
GO
