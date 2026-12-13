-- Opretter FravaerDB med tabeller, constraints og opdigtede testdata.
-- Alle navne og alt fravær er opdigtet (ingen rigtige persondata, GDPR).
-- Kan altid køres igen: alle tabeller slettes og oprettes på ny, så alle data nulstilles.
-- Gem filen som UTF-8 med BOM, pga. danske karakterer æ, ø og å.

---------------------------------------------------------------------------
-- Database med dansk collation
---------------------------------------------------------------------------

-- Danish_Norwegian_CI_AS sorterer tekst efter det danske alfabet: Æ, Ø og Å kommer efter Z, og "Aa"
-- sorteres som "Å". CI = skelner ikke mellem store og små bogstaver, AS = skelner mellem accenter (fx "e" og "é").
IF DB_ID('FravaerDB') IS NULL
    CREATE DATABASE FravaerDB COLLATE Danish_Norwegian_CI_AS;
GO

USE FravaerDB;
GO

-- Slettes i omvendt rækkefølge af fremmednøglerne
DROP TABLE IF EXISTS dbo.ATTENDANCE;
DROP TABLE IF EXISTS dbo.ABSENCETYPE;
DROP TABLE IF EXISTS dbo.LESSON;
DROP TABLE IF EXISTS dbo.STUDENT_PERSON_TEAM;
DROP TABLE IF EXISTS dbo.TEAM;
DROP TABLE IF EXISTS dbo.STUDENT_PERSON;
DROP TABLE IF EXISTS dbo.SCHOOLCLASS;
GO

---------------------------------------------------------------------------
-- Tabeller
---------------------------------------------------------------------------

CREATE TABLE dbo.SCHOOLCLASS (                    -- Klasse
    SchoolClassId    INT IDENTITY(1,1) NOT NULL,
    Name             NVARCHAR(10) NOT NULL,       -- fx "1.a"
    ClassYear        INT NOT NULL,                -- årgang
    CONSTRAINT PK_SchoolClass PRIMARY KEY (SchoolClassId),
    CONSTRAINT UQ_SchoolClass_Name_ClassYear UNIQUE (Name, ClassYear)   -- kun én "1.a" pr. årgang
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
    Name             NVARCHAR(50) NOT NULL,       -- fx "1.a Matematik"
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
    AbsenceRate      DECIMAL(3,2) NULL,           -- andel af lektionen: 0.5 eller 1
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
    CONSTRAINT CK_Attendance_AbsenceRate CHECK (AbsenceRate IN (0.5, 1.0)),
    -- Til stede: hverken AbsenceRate eller AbsenceTypeId. Fraværende: AbsenceRate skal udfyldes.
    CONSTRAINT CK_Attendance_Status CHECK (
        (Status = 'Present' AND AbsenceRate IS NULL AND AbsenceTypeId IS NULL)
     OR (Status = 'Absent'  AND AbsenceRate IS NOT NULL)
    )
);

-- Fremmednøgler får ikke automatisk et indeks. Student_PersonId er dækket af UNIQUE-constrainten
-- (den er første kolonne). LessonId er nummer to og får derfor sit eget indeks. Bruges til fravær pr.
-- hold/klasse og til kontrol af fremmednøglen, når en lektion slettes.
CREATE INDEX IX_Attendance_LessonId ON dbo.ATTENDANCE (LessonId);
GO

-- Alle fremmednøgler bruger standarden ON DELETE NO ACTION: en række kan ikke slettes, så længe andre
-- rækker refererer til den, så fraværshistorik ikke kan forsvinde ved et uheld.

---------------------------------------------------------------------------
-- Faste testdata
---------------------------------------------------------------------------

INSERT INTO dbo.SCHOOLCLASS (Name, ClassYear) VALUES
(N'1.a', 2026), (N'2.b', 2025), (N'3.c', 2024);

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

INSERT INTO dbo.ABSENCETYPE (Name, Included) VALUES
(N'Sygdom',                   1),
(N'Private forhold',          1),
(N'Skolerelateret aktivitet', 0);

-- Ét hold pr. klasse pr. fag, fx "1.a Dansk"
INSERT INTO dbo.TEAM (Name, Year)
SELECT c.Name + N' ' + s.Subject, 2026
FROM dbo.SCHOOLCLASS c
CROSS JOIN (VALUES (1, N'Dansk'), (2, N'Matematik'), (3, N'Engelsk'), (4, N'Historie')) AS s(SubjectNo, Subject)
ORDER BY c.SchoolClassId, s.SubjectNo;

-- Hver elev går på alle fire hold i sin klasse
INSERT INTO dbo.STUDENT_PERSON_TEAM (Student_PersonId, TeamId)
SELECT sp.Student_PersonId, t.TeamId
FROM dbo.STUDENT_PERSON sp
JOIN dbo.SCHOOLCLASS c ON c.SchoolClassId = sp.SchoolClassId
JOIN dbo.TEAM t ON t.Name LIKE c.Name + N' %';
GO

---------------------------------------------------------------------------
-- Genererede lektioner: 4 lektioner hver hverdag fra 17. august til 20. november 2026
---------------------------------------------------------------------------

WITH Days AS (
    SELECT TOP (96) DATEADD(DAY, ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1, CAST('2026-08-17' AS DATE)) AS Date
    FROM sys.all_objects
),
SchoolDays AS (
    -- 1900-01-01 var en mandag, så 0-4 = mandag-fredag (uafhængigt af serverens sprogindstillinger)
    SELECT Date, DATEDIFF(DAY, '19000101', Date) % 7 AS Weekday
    FROM Days
    WHERE DATEDIFF(DAY, '19000101', Date) % 7 < 5
),
Slots AS (
    SELECT * FROM (VALUES
        (1, CAST('08:15' AS TIME(0)), CAST('09:45' AS TIME(0))),
        (2, CAST('10:00' AS TIME(0)), CAST('11:30' AS TIME(0))),
        (3, CAST('12:00' AS TIME(0)), CAST('13:30' AS TIME(0))),
        (4, CAST('13:45' AS TIME(0)), CAST('15:15' AS TIME(0)))
    ) AS s(LessonNumber, StartTime, EndTime)
),
ClassTeams AS (
    -- Nummererer hver klasses fire hold 0-3, så skemaet kan skifte mellem dem
    SELECT c.SchoolClassId, t.TeamId,
           ROW_NUMBER() OVER (PARTITION BY c.SchoolClassId ORDER BY t.TeamId) - 1 AS TeamNo
    FROM dbo.SCHOOLCLASS c
    JOIN dbo.TEAM t ON t.Name LIKE c.Name + N' %'
)
INSERT INTO dbo.LESSON (TeamId, Date, StartTime, EndTime, LessonNumber)
SELECT ct.TeamId, d.Date, s.StartTime, s.EndTime, s.LessonNumber
FROM SchoolDays d
CROSS JOIN Slots s
JOIN ClassTeams ct ON ct.TeamNo = (d.Weekday + s.LessonNumber) % 4;
GO

---------------------------------------------------------------------------
-- Genereret fremmøde: én række pr. elev pr. lektion på elevens hold
---------------------------------------------------------------------------

-- Hvor ofte hver elev er fraværende (promille), så statistikken har noget at vise
DECLARE @Rate TABLE (Student_PersonId INT PRIMARY KEY, AbsencePerMille INT);
INSERT INTO @Rate VALUES
(1, 30), (2, 120), (3, 10), (4, 250),
(5, 50), (6, 80),  (7, 20), (8, 180),
(9, 40), (10, 60), (11, 5), (12, 100);

WITH Registrations AS (
    SELECT spt.Student_PersonId, l.LessonId, l.Date, l.LessonNumber, r.AbsencePerMille,
           -- To "tilfældige" tal pr. elev og lektion, som er ens ved hver kørsel
           ABS(CHECKSUM(HASHBYTES('MD5', CONCAT(spt.Student_PersonId, '-', l.LessonId)))) % 1000 AS Roll,
           ABS(CHECKSUM(HASHBYTES('MD5', CONCAT(l.LessonId, '/', spt.Student_PersonId)))) % 100 AS Kind
    FROM dbo.STUDENT_PERSON_TEAM spt
    JOIN dbo.LESSON l ON l.TeamId = spt.TeamId
    JOIN @Rate r ON r.Student_PersonId = spt.Student_PersonId
),
Marked AS (
    SELECT *,
           CASE
               WHEN Roll < AbsencePerMille THEN 1
               -- Ekstra fravær i første lektion om mandagen
               WHEN LessonNumber = 1 AND DATEDIFF(DAY, '19000101', Date) % 7 = 0
                    AND Roll < AbsencePerMille + 80 THEN 1
               ELSE 0
           END AS IsAbsent
    FROM Registrations
)
INSERT INTO dbo.ATTENDANCE (Student_PersonId, LessonId, Status, AbsenceRate, AbsenceTypeId)
SELECT Student_PersonId, LessonId,
       CASE WHEN IsAbsent = 1 THEN 'Absent' ELSE 'Present' END,
       CASE WHEN IsAbsent = 0 THEN NULL
            WHEN Kind % 4 = 0 THEN 0.5          -- en fjerdedel af fraværet er en halv lektion
            ELSE 1.0 END,
       CASE WHEN IsAbsent = 0 THEN NULL
            WHEN Kind < 60 THEN 1              -- Sygdom
            WHEN Kind < 80 THEN 2              -- Private forhold
            WHEN Kind < 90 THEN 3              -- Skolerelateret aktivitet (tæller ikke med)
            ELSE NULL END                      -- ingen årsag registreret (tæller med)
FROM Marked;
GO

-- Hurtig kontrol: fravær pr. elev, sorteret efter det danske alfabet
SELECT sp.LastName + N', ' + sp.FirstName AS Student,
       COUNT(*) AS Lessons,
       SUM(CASE WHEN a.Status = 'Absent' AND ISNULL(t.Included, 1) = 1
                THEN a.AbsenceRate ELSE 0 END) AS AbsentLessons
FROM dbo.ATTENDANCE a
JOIN dbo.STUDENT_PERSON sp ON sp.Student_PersonId = a.Student_PersonId
LEFT JOIN dbo.ABSENCETYPE t ON t.AbsenceTypeId = a.AbsenceTypeId
GROUP BY sp.Student_PersonId, sp.FirstName, sp.LastName
ORDER BY sp.LastName, sp.FirstName;
GO
