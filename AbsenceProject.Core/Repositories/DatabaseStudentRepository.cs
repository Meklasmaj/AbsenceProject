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

        // Fælles start på query for metoderne GetAll, GetById, GetByClassName: Student joined med SchoolClass
        private const string SelectStudents = @"
        SELECT s.StudentId, s.FirstName, s.LastName,
               c.SchoolClassId, c.Name AS ClassName, c.Year AS ClassYear
        FROM Student s
        JOIN SchoolClass c ON c.SchoolClassId = s.SchoolClassId";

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
                SelectStudents + " WHERE s.StudentId = @StudentId",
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
                startYear: reader.GetInt32(reader.GetOrdinal("ClassYear")));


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
