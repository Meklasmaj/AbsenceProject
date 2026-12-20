using System.Globalization;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;

namespace AbsenceProject.Core.Repositories
{
    // Gemmer elever i en liste i stedet for i databasen, fx til unit tests. Data forsvinder, når programmet lukkes
    public class InMemoryStudentRepository : IStudentRepository
    {
        // Sorterer efter det danske alfabet ligesom databasens collation: Æ, Ø og Å kommer efter Z
        private static readonly StringComparer DanishComparer = StringComparer.Create(new CultureInfo("da-DK"), ignoreCase: true);

        private readonly List<Student> _students = new List<Student>();
        private int _nextId = 1; // Svarer til IDENTITY(1,1) i databasen
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly HashSet<int> _counselorClassIds = new HashSet<int>(); // Klasser, som den "indloggede" studievejleder er studievejleder for

        // attendanceRepository bruges i Remove, så elevens fremmøde slettes sammen med eleven
        public InMemoryStudentRepository(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        // De elever, den "indloggede" må se. Svarer til vVisibleStudent i databasen.
        // Uden klasser opfører repository sig som administratoren og viser alle elever
        private IEnumerable<Student> VisibleStudents()
        {
            if (_counselorClassIds.Count == 0)
                return _students;

            return _students.Where(s => s.SchoolClass != null && _counselorClassIds.Contains(s.SchoolClass.SchoolClassId));
        }

        public List<Student> GetAll()
        {
            return VisibleStudents()
                .OrderBy(s => s.LastName, DanishComparer)
                .ThenBy(s => s.FirstName, DanishComparer)
                .ToList();
        }

        // Returnerer null, hvis eleven ikke findes eller ikke må ses
        public Student? GetById(int id)
        {
            return VisibleStudents().FirstOrDefault(s => s.StudentId == id);
        }

        public List<Student> GetByClassName(string className)
        {
            return GetAll()
                .Where(s => string.Equals(s.SchoolClass?.Name, className, StringComparison.OrdinalIgnoreCase)) // Skelner ikke mellem store og små bogstaver
                .ToList();
        }

        public List<Student> SearchByName(string searchText)
        {
            return VisibleStudents()
                .Where(s => s.FullName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) // Svarer til LIKE '%searchText%' i databasen
                .OrderBy(s => s.FirstName, DanishComparer)
                .ThenBy(s => s.LastName, DanishComparer)
                .ToList();
        }

        // Gør den "indloggede" til studievejleder for klassen, så GetAll osv. kun viser elever i de tilføjede klasser.
        // Svarer til en række i EMPLOYEE_PERSON_SCHOOLCLASS. Findes ikke i IStudentRepository, fordi det kun bruges til testdata
        public void AddCounselorClass(int schoolClassId)
        {
            _counselorClassIds.Add(schoolClassId);
        }

        public void Add(Student student)
        {
            if (student.SchoolClass == null)
                throw new ArgumentException("En elev skal tilhøre en klasse", nameof(student));

            _students.Add(new Student(student.FirstName, student.LastName, _nextId, student.SchoolClass));
            _nextId++;
        }

        public void Update(Student student)
        {
            if (student.SchoolClass == null)
                throw new ArgumentException("En elev skal tilhøre en klasse", nameof(student));

            var existing = _students.FirstOrDefault(s => s.StudentId == student.StudentId); // Update og Remove er kun til administratoren, så der filtreres ikke
            if (existing == null)
                throw new KeyNotFoundException("Eleven findes ikke.");

            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
            existing.SchoolClass = student.SchoolClass;
        }

        // Sletter også elevens fremmøde ligesom usp_Student_Remove i databasen
        public void Remove(int id)
        {
            var existing = _students.FirstOrDefault(s => s.StudentId == id);
            if (existing == null)
                throw new KeyNotFoundException("Eleven findes ikke.");

            foreach (var attendance in _attendanceRepository.GetByStudentId(id))
                _attendanceRepository.Remove(attendance.AttendanceId);

            _students.Remove(existing);
        }
    }
}
