using AbsenceProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
using AbsenceProject.Core.Interfaces;

namespace AbsenceProject.Core.Repositories
{
    public class DatabaseStudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public void Add(Student student)
        {
            if (student.SchoolClass == null)
                throw new ArgumentException("En elev skal tilhøre en klasse", nameof(student));

            string query = "INSERT INTO STUDENT_PERSON (FirstName, LastName, SchoolClassId) " +
                           "VALUES (@FirstName, @LastName, @SchoolClassId)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FirstName", student.FirstName);
                command.Parameters.AddWithValue("@LastName", student.LastName);
                command.Parameters.AddWithValue("@SchoolClassId", student.SchoolClass.SchoolClassId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Update(Student student)
        {
            if (student.SchoolClass == null)
                throw new ArgumentException("En elev skal tilhøre en klasse", nameof(student));

            string query = "UPDATE STUDENT_PERSON " +
                           "SET FirstName = @FirstName, LastName = @LastName, SchoolClassId = @SchoolClassId " +
                           "WHERE Student_PersonId = @StudentId";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@FirstName", student.FirstName);
                command.Parameters.AddWithValue("@LastName", student.LastName);
                command.Parameters.AddWithValue("@SchoolClassId", student.SchoolClass.SchoolClassId);
                command.Parameters.AddWithValue("@StudentId", student.StudentId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Remove(int id)
        {
            // Først slettes de rækker I ATTENDANCE og STUDENT_PERSON_TEAM der refererer til eleven
            // Ellers vil ON DELETE NO ACTION afvise sletningen.
            string query = "DELETE FROM ATTENDANCE WHERE Student_PersonId = @StudentId; " +
                           "DELETE FROM STUDENT_PERSON_TEAM WHERE Student_PersonId = @StudentId; " +
                           "DELETE FROM STUDENT_PERSON WHERE Student_PersonId = @StudentId;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    SqlCommand command = new SqlCommand(query, connection, transaction); //query bestående af 3 DELETE statements behandles som en transaction
                    command.Parameters.AddWithValue("@StudentId", id);
                    command.ExecuteNonQuery(); // command udføres, men er ikke permanent og kan kun ses af den udførende

                    transaction.Commit(); // Transaktionen er permanent og kan ses af andre.
                }
                catch
                {
                    transaction.Rollback(); // Hvis command.ExecuteNonQuery() fejler, rulles alle ændringer tilbage
                    throw;
                }
            }
        }


        // Fælles start på query for metoderne GetAll, GetById, GetByClassName: Student joined med SchoolClass (INNER JOIN)
        private const string SelectStudents = @"
        SELECT s.Student_PersonId AS StudentId, s.FirstName, s.LastName,
               c.SchoolClassId, c.Name AS ClassName, c.ClassYear
        FROM STUDENT_PERSON s
        JOIN SCHOOLCLASS c ON c.SchoolClassId = s.SchoolClassId";

        public DatabaseStudentRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Student> GetAll()
        {
            using var connection = new SqlConnection(_connectionString); // using: Dispose() kaldes når var ikke er i scope længere.
            connection.Open();

            using var command = new SqlCommand(
                SelectStudents + " ORDER BY s.LastName, s.FirstName",
                connection);

            return ReadStudents(command);
        }

        public Student? GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand(
                SelectStudents + " WHERE s.Student_PersonId = @StudentId",
                connection);
            command.Parameters.AddWithValue("@StudentId", id); // SQL behandler Id som parameter. Evt. forsøg på SQL-injection forhindres

            return ReadStudents(command).FirstOrDefault();
        }

        public List<Student> GetByClassName(string className)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand(
                SelectStudents + " WHERE c.Name = @ClassName ORDER BY s.LastName, s.FirstName",
                connection);
            command.Parameters.AddWithValue("@ClassName", className);

            return ReadStudents(command);
        }

        public List<Student> SearchByName(string searchText)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            using var command = new SqlCommand(
                SelectStudents + @"
            WHERE s.FirstName + ' ' + s.LastName LIKE @Search
            ORDER BY s.FirstName, s.LastName",
                connection);
            command.Parameters.AddWithValue("@Search", "%" + searchText + "%"); // % wildcard til LIKE

            return ReadStudents(command);
        }

        private static List<Student> ReadStudents(SqlCommand command)     // Indlæs Student attributter fra DB til C# objekter
        {
            var students = new List<Student>();

            using var reader = command.ExecuteReader();
            while (reader.Read()) // Så længe der er rækker i queryen
            {
                var schoolClass = new SchoolClass( // Nyt SchoolClass objekt
                schoolClassId: reader.GetInt32(reader.GetOrdinal("SchoolClassId")), // Indlæs rækkens værdi for den angivne kolonne
                name: reader.GetString(reader.GetOrdinal("ClassName")),
                startYear: reader.GetInt32(reader.GetOrdinal("ClassYear")),
                educationId: reader.GetInt32(reader.GetOrdinal("EducationId")));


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
