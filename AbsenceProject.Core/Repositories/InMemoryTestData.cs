using AbsenceProject.Core.Models;

namespace AbsenceProject.Core.Repositories
{
    // Fylder InMemory-repositories med de samme opdigtede testdata som CreateDatabase.sql.
    // Rettes testdata det ene sted, skal de også rettes det andet sted
    public static class InMemoryTestData
    {
        // Begge repositories skal være tomme, så eleverne får id 1-12.
        // Parametrene er InMemory-klasserne og ikke interfaces, så testdata ikke kan blive skrevet til databasen ved en fejl
        public static void Fill(InMemoryStudentRepository students, InMemoryAttendanceRepository attendances)
        {
            if (students.GetAll().Count > 0 || attendances.GetAll().Count > 0)
                throw new InvalidOperationException("Repositories skal være tomme, før de fyldes med testdata.");

            AddStudents(students);
            AddAttendances(students, attendances, CreateLessons());
            AddAbsences(attendances);
            AddCounselorClasses(students, attendances);
        }

        // Hanne er studievejleder for 1.a (id 1) og 1.b (id 2) ligesom i CreateDatabase.sql.
        // Derefter viser GetAll osv. kun elever og fremmøde i de to klasser, ligesom når login_hanne bruger databasen.
        // Begge repositories skal kende klasserne, så de viser de samme elever.
        // Tilføjes til sidst, fordi AddAttendances og AddAbsences skal kunne se alle elever
        private static void AddCounselorClasses(InMemoryStudentRepository students, InMemoryAttendanceRepository attendances)
        {
            foreach (int schoolClassId in new[] { 1, 2 })
            {
                students.AddCounselorClass(schoolClassId);
                attendances.AddCounselorClass(schoolClassId);
            }
        }

        private static void AddStudents(InMemoryStudentRepository students)
        {
            var stx = new Education(1, "STX", new DateOnly(2026, 8, 17), new DateOnly(2029, 6, 30));

            var class1a = new SchoolClass(1, "1.a", 2026, stx);
            var class1b = new SchoolClass(2, "1.b", 2026, stx);
            var class1c = new SchoolClass(3, "1.c", 2026, stx);

            // Id er 0, fordi repository selv tildeler id 1-12 i den rækkefølge, eleverne tilføjes
            students.Add(new Student("Anna", "Jensen", 0, class1a));
            students.Add(new Student("Mads", "Hansen", 0, class1a));
            students.Add(new Student("Sofie", "Nielsen", 0, class1a));
            students.Add(new Student("Oliver", "Ørsted", 0, class1a));
            students.Add(new Student("Emma", "Andersen", 0, class1b));
            students.Add(new Student("Lucas", "Christensen", 0, class1b));
            students.Add(new Student("Freja", "Larsen", 0, class1b));
            students.Add(new Student("Noah", "Sørensen", 0, class1b));
            students.Add(new Student("Ida", "Rasmussen", 0, class1c));
            students.Add(new Student("William", "Jørgensen", 0, class1c));
            students.Add(new Student("Clara", "Aagaard", 0, class1c));
            students.Add(new Student("Victor", "Madsen", 0, class1c));
        }

        // 4 lektioner hver hverdag i fire uger, fra 23. november til 18. december 2026
        private static List<Lesson> CreateLessons()
        {
            // Hvert fag har tre hold: A, B og C
            var dansk = new Team[] { new Team(1, "Dansk A", 2026), new Team(2, "Dansk B", 2026), new Team(3, "Dansk C", 2026) };
            var matematik = new Team[] { new Team(4, "Matematik A", 2026), new Team(5, "Matematik B", 2026), new Team(6, "Matematik C", 2026) };
            var engelsk = new Team[] { new Team(7, "Engelsk A", 2026), new Team(8, "Engelsk B", 2026), new Team(9, "Engelsk C", 2026) };
            var historie = new Team[] { new Team(10, "Historie A", 2026), new Team(11, "Historie B", 2026), new Team(12, "Historie C", 2026) };

            var lessons = new List<Lesson>();
            var firstMonday = new DateOnly(2026, 11, 23);

            for (int week = 0; week < 4; week++) // Alle fire uger har samme skema
            {
                var monday = firstMonday.AddDays(week * 7);
                AddSchoolDay(lessons, monday, dansk, matematik, engelsk, historie);
                AddSchoolDay(lessons, monday.AddDays(1), matematik, engelsk, historie, dansk); // Tirsdag
                AddSchoolDay(lessons, monday.AddDays(2), engelsk, historie, dansk, matematik); // Onsdag
                AddSchoolDay(lessons, monday.AddDays(3), historie, dansk, matematik, engelsk); // Torsdag
                AddSchoolDay(lessons, monday.AddDays(4), dansk, engelsk, matematik, historie); // Fredag
            }

            return lessons;
        }

        // Tilføjer dagens fire lektioner. first er holdene i det fag, der ligger i 1. lektion, osv.
        private static void AddSchoolDay(List<Lesson> lessons, DateOnly date, Team[] first, Team[] second, Team[] third, Team[] fourth)
        {
            AddLessons(lessons, first, date, new TimeOnly(8, 15), new TimeOnly(9, 45), 1);
            AddLessons(lessons, second, date, new TimeOnly(10, 0), new TimeOnly(11, 30), 2);
            AddLessons(lessons, third, date, new TimeOnly(12, 0), new TimeOnly(13, 30), 3);
            AddLessons(lessons, fourth, date, new TimeOnly(13, 45), new TimeOnly(15, 15), 4);
        }

        // A-, B- og C-holdet i samme fag har lektion på samme tid
        private static void AddLessons(List<Lesson> lessons, Team[] teams, DateOnly date, TimeOnly startTime, TimeOnly endTime, int lessonNumber)
        {
            foreach (var team in teams)
            {
                int lessonId = lessons.Count + 1; // Svarer til IDENTITY(1,1) i databasen
                lessons.Add(new Lesson(lessonId, team, date, startTime, endTime, lessonNumber));
            }
        }

        // Registrerer alle elever som til stede i alle lektioner på deres egne hold
        private static void AddAttendances(InMemoryStudentRepository students, InMemoryAttendanceRepository attendances, List<Lesson> lessons)
        {
            // TeamId for hver elevs hold. Rækkefølge på hver linje: dansk, matematik, engelsk, historie
            var teamIds = new Dictionary<int, int[]>
            {
                { 1, new int[] { 1, 4, 8, 12 } },  // Anna: A, A, B, C
                { 2, new int[] { 1, 5, 9, 10 } },  // Mads: A, B, C, A
                { 3, new int[] { 2, 6, 7, 11 } },  // Sofie: B, C, A, B
                { 4, new int[] { 3, 5, 7, 11 } },  // Oliver: C, B, A, B
                { 5, new int[] { 1, 6, 8, 10 } },  // Emma: A, C, B, A
                { 6, new int[] { 2, 4, 9, 10 } },  // Lucas: B, A, C, A
                { 7, new int[] { 2, 5, 7, 12 } },  // Freja: B, B, A, C
                { 8, new int[] { 3, 4, 8, 11 } },  // Noah: C, A, B, B
                { 9, new int[] { 1, 5, 9, 12 } },  // Ida: A, B, C, C
                { 10, new int[] { 2, 6, 7, 11 } }, // William: B, C, A, B
                { 11, new int[] { 3, 4, 8, 10 } }, // Clara: C, A, B, A
                { 12, new int[] { 3, 6, 9, 12 } }  // Victor: C, C, C, C
            };

            foreach (var student in students.GetAll()) // Eleverne hentes fra repository, så de har deres tildelte id
            {
                foreach (var lesson in lessons)
                {
                    if (teamIds[student.StudentId].Contains(lesson.Team.TeamId))
                        attendances.Add(new Attendance(0, student, lesson, AttendanceStatus.Present, null));
                }
            }
        }

        // Retter udvalgte registreringer til fravær
        private static void AddAbsences(InMemoryAttendanceRepository attendances)
        {
            var sygdom = new AbsenceType(1, "Sygdom", true);
            var privat = new AbsenceType(2, "Private forhold", true);
            var skole = new AbsenceType(3, "Skolerelateret aktivitet", false); // Tæller ikke med i fraværet

            // Anna: syg en hel dag
            SetAbsent(attendances, 1, new DateOnly(2026, 11, 30), 1, sygdom);

            // Mads: syg to dage
            SetAbsent(attendances, 2, new DateOnly(2026, 12, 9), 1, sygdom);
            SetAbsent(attendances, 2, new DateOnly(2026, 12, 10), 1, sygdom);

            // Oliver: ingen årsag registreret
            for (int week = 0; week < 4; week++)
            {
                var monday = new DateOnly(2026, 11, 23).AddDays(week * 7);
                SetAbsent(attendances, 4, monday, 0.5, null, 1);              // Kommer for sent til første lektion hver mandag
                SetAbsent(attendances, 4, monday.AddDays(4), 1, null, 3, 4);  // Mangler i de to sidste lektioner hver fredag
            }

            // Emma: fri en hel dag af private grunde
            SetAbsent(attendances, 5, new DateOnly(2026, 12, 4), 1, privat);

            // Noah: syg en hel uge, fra mandag den 7. december
            for (int day = 0; day < 5; day++)
                SetAbsent(attendances, 8, new DateOnly(2026, 12, 7).AddDays(day), 1, sygdom);

            // William: går midt i sidste lektion en enkelt dag af private grunde
            SetAbsent(attendances, 10, new DateOnly(2026, 12, 1), 0.5, privat, 4);

            // Hele 1.c (elev 9-12): på ekskursion en hel dag
            for (int studentId = 9; studentId <= 12; studentId++)
                SetAbsent(attendances, studentId, new DateOnly(2026, 12, 17), 1, skole);
        }

        // Sætter en elev til fraværende på en dato. Uden lessonNumbers gælder det hele dagen
        private static void SetAbsent(InMemoryAttendanceRepository attendances, int studentId, DateOnly date,
            double absenceRate, AbsenceType? absenceType, params int[] lessonNumbers)
        {
            foreach (var attendance in attendances.GetByStudentId(studentId))
            {
                bool isRightLesson = lessonNumbers.Length == 0 || lessonNumbers.Contains(attendance.Lesson.LessonNumber);

                if (attendance.Lesson.Date == date && isRightLesson)
                {
                    attendance.Status = AttendanceStatus.Absent;
                    attendance.AbsenceRate = absenceRate;
                    attendance.AbsenceType = absenceType;
                    attendances.Update(attendance);
                }
            }
        }
    }
}