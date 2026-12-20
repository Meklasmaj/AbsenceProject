using System.Data;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using Microsoft.Data.SqlClient;

namespace AbsenceProject.Core.Repositories
{
    public class DatabaseStudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public DatabaseStudentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Student> GetAll()
        {
            using var connection = new SqlConnection(_connectionString); // using: Dispose() kaldes når var ikke er i scope længere.
            using var command = new SqlCommand("dbo.usp_Student_GetAll", connection);
            command.CommandType = CommandType.StoredProcedure; // Fortæller, at teksten er navnet på en stored procedure og ikke en query

            connection.Open();
            return ReadStudents(command);
        }

        // Returnerer null, hvis eleven ikke findes
        public Student? GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_GetById", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id; // SQL behandler Id som parameter. Evt. forsøg på SQL-injection forhindres

            connection.Open();
            return ReadStudents(command).FirstOrDefault();
        }

        public List<Student> GetByClassName(string className)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_GetByClassName", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@ClassName", SqlDbType.NVarChar, 10).Value = className; // Type og længde svarer til parameteren i proceduren

            connection.Open();
            return ReadStudents(command);
        }

        public List<Student> SearchByName(string searchText)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_SearchByName", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@SearchText", SqlDbType.NVarChar, 101).Value = searchText; // % wildcard til LIKE tilføjes i proceduren

            connection.Open();
            return ReadStudents(command);
        }

        // Ingen parameter: proceduren finder selv den indloggede studievejleder via SUSER_SNAME().
        // Det er den eneste elev-procedure, som rolle_studievejleder har adgang til
        public List<Student> GetForCounselor()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_GetForCounselor", connection);
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            return ReadStudents(command);
        }

        // Add og Update er beregnet til importen fra Lectio
        public void Add(Student student)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_Add", connection);
            command.CommandType = CommandType.StoredProcedure;
            AddStudentParameters(command, student);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Update(Student student)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_Update", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;
            AddStudentParameters(command, student);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // Sletter også elevens fremmøde og holdtilknytninger. Transaktionen ligger i proceduren,
        // så der skal ikke bruges BeginTransaction, Commit og Rollback her
        public void Remove(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Student_Remove", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }

        // Fælles for Add og Update
        private static void AddStudentParameters(SqlCommand command, Student student)
        {
            if (student.SchoolClass == null)
                throw new ArgumentException("En elev skal tilhøre en klasse", nameof(student));

            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = student.FirstName;
            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = student.LastName;
            command.Parameters.Add("@SchoolClassId", SqlDbType.Int).Value = student.SchoolClass.SchoolClassId;
        }

        private static List<Student> ReadStudents(SqlCommand command)     // Indlæs Student attributter fra DB til C# objekter
        {
            var students = new List<Student>();

            using var reader = command.ExecuteReader();
            while (reader.Read()) // Så længe der er rækker i resultatet
            {
                var schoolClass = new SchoolClass( // Nyt SchoolClass objekt
                    schoolClassId: reader.GetInt32(reader.GetOrdinal("SchoolClassId")), // Indlæs rækkens værdi for den angivne kolonne
                    name: reader.GetString(reader.GetOrdinal("ClassName")),
                    startYear: reader.GetInt32(reader.GetOrdinal("ClassYear")),
                    education: new Education( // Klassens uddannelse
                        educationId: reader.GetInt32(reader.GetOrdinal("EducationId")),
                        type: reader.GetString(reader.GetOrdinal("EducationType")),
                        startDate: reader.GetFieldValue<DateOnly>(reader.GetOrdinal("EducationStartDate")), // DATE i SQL svarer til DateOnly i C#
                        endDate: reader.GetFieldValue<DateOnly>(reader.GetOrdinal("EducationEndDate"))));

                var student = new Student( // Nyt Student objekt med tilhørende SchoolClass
                    firstName: reader.GetString(reader.GetOrdinal("FirstName")),
                    lastName: reader.GetString(reader.GetOrdinal("LastName")),
                    studentId: reader.GetInt32(reader.GetOrdinal("StudentId")),
                    schoolClass: schoolClass);
                students.Add(student); // Tilføj student objekt til listen
            }

            return students; // Returner fundne students
        }
    }
}
