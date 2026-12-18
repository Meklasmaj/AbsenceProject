using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Repositories;

namespace AbsenceProject.Core.Services;

public class AbsenceService
{
    private InMemoryStudentRepository _studentRepository;
    private InMemoryAttendanceRepository _attendanceRepository;

    public AbsenceService(InMemoryStudentRepository studentRepository, InMemoryAttendanceRepository attendanceRepository)
    {
        _studentRepository = studentRepository;
        _attendanceRepository = attendanceRepository;
    }
    
    public (string, string, string) CalculateAbsence(Student student, DateOnly startDate, DateOnly endDate)
    {
        
        List<Attendance> attendances = _attendanceRepository.GetByStudentId(student.StudentId);
        List<Attendance> periodAttendances = new List<Attendance>();
        double totalAbsentCount = 0;
        double periodAbsentCount = 0;
        List<Lesson> lessons = new List<Lesson>();

        foreach (Attendance attendance in attendances)
        {
            if (attendance.Lesson.Date >= startDate && attendance.Lesson.Date <= endDate)
            {
                // Adds attendances for period
                periodAttendances.Add(attendance);
            }
            
            if (attendance.Status == AttendanceStatus.Absent && attendance.AbsenceType.IsIncluded)
            {
                // Adds absence in a set timeframe
                if (attendance.Lesson.Date >= startDate &&
                    attendance.Lesson.Date <= endDate)
                {
                    periodAbsentCount++;
                }
                
                // Adds every absence
                totalAbsentCount++;

                // Adds unique absent lessons
                if (!lessons.Contains(attendance.Lesson))
                {
                    lessons.Add(attendance.Lesson);
                }
            }
            
        }
        
        return ((periodAbsentCount / periodAttendances.Count * 100).ToString("F0"),
            (totalAbsentCount / attendances.Count * 100).ToString("F0"),
            lessons.Count.ToString("F0"));
    }
}