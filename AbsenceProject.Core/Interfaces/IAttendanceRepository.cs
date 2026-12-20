using AbsenceProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Interfaces
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        List<Attendance> GetByStudentId(int studentId);
        List<Attendance> GetForMentor(); // Kun fremmøde for elever, som den indloggede medarbejder er mentor for
    }
}
