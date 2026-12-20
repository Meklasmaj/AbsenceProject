using System.Globalization;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;

namespace AbsenceProject.Core.Repositories
{
    // Gemmer fremmøde i en liste i stedet for i databasen, fx til unit tests. Data forsvinder, når programmet lukkes
    public class InMemoryAttendanceRepository : IAttendanceRepository
    {
        // Sorterer efter det danske alfabet ligesom databasens collation: Æ, Ø og Å kommer efter Z
        private static readonly StringComparer DanishComparer = StringComparer.Create(new CultureInfo("da-DK"), ignoreCase: true);

        private readonly List<Attendance> _attendances = new List<Attendance>();
        private int _nextId = 1; // Svarer til IDENTITY(1,1) i databasen
        private readonly HashSet<int> _counselorClassIds = new HashSet<int>(); // Klasser, som den "indloggede" studievejleder er studievejleder for

        // Fremmøde for de elever, den "indloggede" må se. Svarer til JOIN på vVisibleStudent i vAttendance.
        // Uden klasser opfører repository sig som administratoren og viser alt fremmøde
        private IEnumerable<Attendance> VisibleAttendances()
        {
            if (_counselorClassIds.Count == 0)
                return _attendances;

            return _attendances.Where(a => a.Student.SchoolClass != null && _counselorClassIds.Contains(a.Student.SchoolClass.SchoolClassId));
        }

        public List<Attendance> GetAll()
        {
            return VisibleAttendances()
                .OrderBy(a => a.Lesson.Date)
                .ThenBy(a => a.Lesson.LessonNumber)
                .ThenBy(a => a.Student.LastName, DanishComparer)
                .ThenBy(a => a.Student.FirstName, DanishComparer)
                .ToList();
        }

        // Returnerer null, hvis fremmødet ikke findes eller ikke må ses
        public Attendance? GetById(int id)
        {
            return VisibleAttendances().FirstOrDefault(a => a.AttendanceId == id);
        }

        // Alt fremmøde for én elev, sorteret efter dato og lektion. Tom liste, hvis eleven ikke findes eller ikke må ses
        public List<Attendance> GetByStudentId(int studentId)
        {
            return VisibleAttendances()
                .Where(a => a.Student.StudentId == studentId)
                .OrderBy(a => a.Lesson.Date)
                .ThenBy(a => a.Lesson.LessonNumber)
                .ToList();
        }

        // Gør den "indloggede" til studievejleder for klassen, så GetAll osv. kun viser fremmøde for klassens elever.
        // Findes ikke i IAttendanceRepository, fordi det kun bruges til testdata
        public void AddCounselorClass(int schoolClassId)
        {
            _counselorClassIds.Add(schoolClassId);
        }

        // AttendanceId kan ikke ændres på et Attendance objekt, så der oprettes et nyt med det tildelte id
        public void Add(Attendance attendance)
        {
            CheckAbsence(attendance);

            // Svarer til UNIQUE (Student_PersonId, LessonId) i databasen
            if (_attendances.Any(a => a.Student.StudentId == attendance.Student.StudentId
                                   && a.Lesson.LessonId == attendance.Lesson.LessonId))
                throw new InvalidOperationException("Eleven har allerede fremmøde for lektionen.");

            _attendances.Add(new Attendance(_nextId, attendance.Student, attendance.Lesson,
                attendance.Status, attendance.AbsenceRate, attendance.AbsenceType));
            _nextId++;
        }

        // Retter status, fravær og fraværstype. Elev og lektion kan ikke ændres
        public void Update(Attendance attendance)
        {
            CheckAbsence(attendance);

            var existing = _attendances.FirstOrDefault(a => a.AttendanceId == attendance.AttendanceId); // Update og Remove er kun til administratoren, så der filtreres ikke
            if (existing == null)
                throw new KeyNotFoundException("Fremmødet findes ikke.");

            existing.Status = attendance.Status;
            existing.AbsenceRate = attendance.AbsenceRate;
            existing.AbsenceType = attendance.AbsenceType;
        }

        public void Remove(int id)
        {
            var existing = _attendances.FirstOrDefault(a => a.AttendanceId == id);
            if (existing == null)
                throw new KeyNotFoundException("Fremmødet findes ikke.");

            _attendances.Remove(existing);
        }

        // Fælles for Add og Update. Svarer til CHECK-constraints på ATTENDANCE i databasen
        private static void CheckAbsence(Attendance attendance)
        {
            if (attendance.Status == AttendanceStatus.Present
                && (attendance.AbsenceRate != null || attendance.AbsenceType != null))
                throw new ArgumentException("En elev, der er til stede, kan ikke have fravær eller fraværstype.", nameof(attendance));

            if (attendance.Status == AttendanceStatus.Absent
                && attendance.AbsenceRate != 0.5 && attendance.AbsenceRate != 1)
                throw new ArgumentException("Fravær skal være 0,5 eller 1 (en halv eller en hel lektion).", nameof(attendance));
        }
    }
}
