using System.Data;
using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using Microsoft.Data.SqlClient;

namespace AbsenceProject.Core.Repositories
{
    public class DatabaseAttendanceRepository : IAttendanceRepository
    {
        private readonly string _connectionString;

        public DatabaseAttendanceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Attendance> GetAll()
        {
            using var connection = new SqlConnection(_connectionString); // using: Dispose() kaldes når var ikke er i scope længere.
            using var command = new SqlCommand("dbo.usp_Attendance_GetAll", connection); // Hent alle rækker fra Attendance tabellen via stored procedure.
            command.CommandType = CommandType.StoredProcedure; // Fortæller, at teksten i command er navnet på en stored procedure og ikke en query

            connection.Open();
            return ReadAttendances(command);
        }

        // Returnerer null, hvis fremmødet ikke findes
        public Attendance? GetById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Attendance_GetById", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@AttendanceId", SqlDbType.Int).Value = id;

            connection.Open();
            return ReadAttendances(command).FirstOrDefault();
        }

        // Alt fremmøde for én elev, sorteret efter dato og lektion. Tom liste, hvis eleven ikke findes
        public List<Attendance> GetByStudentId(int studentId)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Attendance_GetByStudentId", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

            connection.Open();
            return ReadAttendances(command);
        }

        // Ingen parameter: proceduren finder selv den indloggede studievejleder via SUSER_SNAME().
        // Det er den eneste fremmøde-procedure, som rolle_studievejleder har adgang til
        public List<Attendance> GetForCounselor()
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Attendance_GetForCounselor", connection);
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();
            return ReadAttendances(command);
        }

        public void Add(Attendance attendance)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Attendance_Add", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@StudentId", SqlDbType.Int).Value = attendance.Student.StudentId;
            command.Parameters.Add("@LessonId", SqlDbType.Int).Value = attendance.Lesson.LessonId;
            AddAbsenceParameters(command, attendance);

            connection.Open();
            command.ExecuteNonQuery();
        }

        // Retter status, fravær og fraværstype. Elev og lektion kan ikke ændres
        public void Update(Attendance attendance)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Attendance_Update", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@AttendanceId", SqlDbType.Int).Value = attendance.AttendanceId;
            AddAbsenceParameters(command, attendance);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void Remove(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand("dbo.usp_Attendance_Remove", connection);
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.Add("@AttendanceId", SqlDbType.Int).Value = id;

            connection.Open();
            command.ExecuteNonQuery();
        }

        // Fælles for Add og Update
        private static void AddAbsenceParameters(SqlCommand command, Attendance attendance)
        {
            command.Parameters.Add("@Status", SqlDbType.NVarChar, 20).Value = attendance.Status.ToString(); // "Present" eller "Absent"
            command.Parameters.Add("@AbsenceRate", SqlDbType.Decimal).Value = (object?)attendance.AbsenceRate ?? DBNull.Value; // null i C# skal sendes som DBNull til SQL
            command.Parameters.Add("@AbsenceTypeId", SqlDbType.Int).Value = (object?)attendance.AbsenceType?.AbsenceTypeId ?? DBNull.Value;
        }

        private static List<Attendance> ReadAttendances(SqlCommand command)     // Indlæs Attendance rækker fra DB til C# objekter
        {
            var attendances = new List<Attendance>();

            using var reader = command.ExecuteReader();
            while (reader.Read()) // Så længe der er rækker i resultatet
            {
                var schoolClass = new SchoolClass( // Nyt SchoolClass objekt med tilhørende Education
                    schoolClassId: reader.GetInt32(reader.GetOrdinal("SchoolClassId")), // Indlæs rækkens værdi for den angivne kolonne. GetOrdinal er nummeret på SchoolClassId's kolonne i command's SELECT sætning, startende fra 0. 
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

                var team = new Team( // Nyt Team objekt
                    teamId: reader.GetInt32(reader.GetOrdinal("TeamId")),
                    name: reader.GetString(reader.GetOrdinal("TeamName")),
                    startYear: reader.GetInt32(reader.GetOrdinal("TeamYear")));

                var lesson = new Lesson( // Nyt Lesson objekt med tilhørende Team
                    lessonId: reader.GetInt32(reader.GetOrdinal("LessonId")),
                    team: team,
                    date: reader.GetFieldValue<DateOnly>(reader.GetOrdinal("Date")), // DATE i SQL svarer til DateOnly i C#
                    startTime: reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("StartTime")), // TIME i SQL svarer til TimeOnly i C#
                    endTime: reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("EndTime")),
                    lessonNumber: reader.GetInt32(reader.GetOrdinal("LessonNumber")));

                // Fraværstypen er NULL, når eleven er til stede, eller der ikke er registreret en årsag
                AbsenceType? absenceType = null;
                if (!reader.IsDBNull(reader.GetOrdinal("AbsenceTypeId")))
                {
                    absenceType = new AbsenceType(
                        absenceTypeId: reader.GetInt32(reader.GetOrdinal("AbsenceTypeId")),
                        name: reader.GetString(reader.GetOrdinal("AbsenceTypeName")),
                        isIncluded: reader.GetBoolean(reader.GetOrdinal("Included")));
                }

                // AbsenceRate er NULL, når eleven er til stede
                double? absenceRate = null;
                if (!reader.IsDBNull(reader.GetOrdinal("AbsenceRate")))
                    absenceRate = (double)reader.GetDecimal(reader.GetOrdinal("AbsenceRate")); // DECIMAL i SQL svarer til decimal i C#, men Attendance bruger double

                var attendance = new Attendance( // Nyt Attendance objekt med tilhørende Student, Lesson og evt. AbsenceType
                    attendanceId: reader.GetInt32(reader.GetOrdinal("AttendanceId")),
                    student: student,
                    lesson: lesson,
                    status: Enum.Parse<AttendanceStatus>(reader.GetString(reader.GetOrdinal("Status"))), // Teksten "Absent" bliver til AttendanceStatus.Absent
                    absenceRate: absenceRate,
                    absenceType: absenceType);
                attendances.Add(attendance); // Tilføj attendance objekt til listen
            }

            return attendances; // Returner fundne attendances
        }
    }
}
