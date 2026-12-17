using System.Data;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using Microsoft.Data.SqlClient;

namespace AbsenceProject.Core.Repositories
{
    public class DatabaseEmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public DatabaseEmployeeRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Brugeren er den, der står i forbindelsesstrengen, så der er ingen parameter
        public Employee? GetCurrentEmployee()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Employee_GetCurrent", connection);
            command.CommandType = CommandType.StoredProcedure;
            connection.Open();

            using var reader = command.ExecuteReader();
            if (!reader.Read())
                return null; // Loginet er ikke en medarbejder

            // Højst én række, fordi LoginName er UNIQUE
            return new Employee(
                firstName: reader.GetString(reader.GetOrdinal("FirstName")),
                lastName: reader.GetString(reader.GetOrdinal("LastName")),
                employeeId: reader.GetInt32(reader.GetOrdinal("EmployeeId")));
        }
    }
}
