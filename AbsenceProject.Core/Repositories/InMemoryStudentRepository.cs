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
        private readonly HashSet<int> _mentorStudentIds = new HashSet<int>(); // Elever, som den "indloggede" mentor er mentor for

        // attendanceRepository bruges i Remove, så elevens fremmøde slettes sammen med eleven
        public InMemoryStudentRepository(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public List<Student> GetAll()
        {
            return _students
                .OrderBy(s => s.LastName, DanishComparer)
                .ThenBy(s => s.FirstName, DanishComparer)
                .ToList();
        }

        // Returnerer null, hvis eleven ikke findes
        public Student? GetById(int id)
        {
            return _students.FirstOrDefault(s => s.StudentId == id);
        }

        public List<Student> GetByClassName(string className)
        {
            return GetAll()
                .Where(s => string.Equals(s.SchoolClass?.Name, className, StringComparison.OrdinalIgnoreCase)) // Skelner ikke mellem store og små bogstaver
                .ToList();
        }

        public List<Student> SearchByName(string searchText)
        {
            return _students
                .Where(s => s.FullName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) // Svarer til LIKE '%searchText%' i databasen
                .OrderBy(s => s.FirstName, DanishComparer)
                .ThenBy(s => s.LastName, DanishComparer)
                .ToList();
        }

        // Svarer til usp_Student_GetForMentor. Sorteret ligesom GetAll
        public List<Student> GetForMentor()
        {
            return GetAll()
                .Where(s => _mentorStudentIds.Contains(s.StudentId))
                .ToList();
        }

        // Gør den "indloggede" mentor til mentor for eleven. Svarer til Mentor_Employee_PersonId i STUDENT_PERSON.
        // Findes ikke i IStudentRepository, fordi det kun bruges til testdata
        public void AddMentorStudent(int studentId)
        {
            if (GetById(studentId) == null)
                throw new KeyNotFoundException("Eleven findes ikke.");

            _mentorStudentIds.Add(studentId);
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

            var existing = GetById(student.StudentId);
            if (existing == null)
                throw new KeyNotFoundException("Eleven findes ikke.");

            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
            existing.SchoolClass = student.SchoolClass;
        }

        // Sletter også elevens fremmøde ligesom usp_Student_Remove i databasen
        public void Remove(int id)
        {
            var existing = GetById(id);
            if (existing == null)
                throw new KeyNotFoundException("Eleven findes ikke.");

            foreach (var attendance in _attendanceRepository.GetByStudentId(id))
                _attendanceRepository.Remove(attendance.AttendanceId);

            _students.Remove(existing);
            _mentorStudentIds.Remove(id);
        }
    }
}
