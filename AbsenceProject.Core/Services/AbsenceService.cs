using AbsenceProject.Core.Interfaces;
using AbsenceProject.Core.Models;
using AbsenceProject.Core.Repositories;

namespace AbsenceProject.Core.Services;

public class AbsenceService
{
    private IStudentRepository _studentRepository;
    private IAttendanceRepository _attendanceRepository;

    public AbsenceService(IStudentRepository studentRepository, IAttendanceRepository attendanceRepository)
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
            
            if (attendance.Status == AttendanceStatus.Absent && attendance.AbsenceType != null)
            {
                if (attendance.AbsenceType.IsIncluded)
                {
                    // Adds absence in a set timeframe
                    if (attendance.Lesson.Date >= startDate &&
                        attendance.Lesson.Date <= endDate)
                    {
                        periodAbsentCount += attendance.AbsenceRate ?? 0;
                    }
                    
                    // Adds every absence
                    totalAbsentCount += attendance.AbsenceRate ?? 0;

                    // Adds unique absent lessons
                    if (!lessons.Contains(attendance.Lesson))
                    {
                        lessons.Add(attendance.Lesson);
                    }
                }
            }
            else if (attendance.Status == AttendanceStatus.Absent)
            {
                // Adds absence in a set timeframe
                if (attendance.Lesson.Date >= startDate &&
                    attendance.Lesson.Date <= endDate)
                {
                    periodAbsentCount += attendance.AbsenceRate ?? 0;
                }
                    
                // Adds every absence
                totalAbsentCount += attendance.AbsenceRate ?? 0;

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

    public string CalculateWeeklyAbsence(Student student, DateOnly startDate, DateOnly endDate)
    {
        List<Attendance> attendances = _attendanceRepository.GetByStudentId(student.StudentId);
        List<Attendance> weekAttendances = new List<Attendance>();
        double weekAbsentCount = 0;

        foreach (var attendance in attendances)
        {
            if (attendance.Lesson.Date >= startDate && attendance.Lesson.Date <= endDate)
            {
                if (attendance.Status == AttendanceStatus.Absent && attendance.AbsenceType != null)
                {
                    if (attendance.AbsenceType.IsIncluded)
                    {
                        weekAbsentCount += attendance.AbsenceRate ?? 0;
                    }
                }
                else if (attendance.Status == AttendanceStatus.Absent)
                {
                    weekAbsentCount += attendance.AbsenceRate ?? 0;
                }
               
                weekAttendances.Add(attendance);
            }
            
        }

        if (int.TryParse((weekAbsentCount / weekAttendances.Count * 100).ToString("F0"), out int value))
        {
            return (weekAbsentCount / weekAttendances.Count * 100).ToString("F0");
        }
        else
        {
            return 0.ToString("F0");
        }

    }

    public (string, string, string, string) FetchLessonDetails(Student student, int index)
    {
        List<Attendance> attendances = _attendanceRepository.GetByStudentId(student.StudentId);
        attendances.Reverse();
        Attendance? attendance = null;
        Lesson? lesson = null;

        foreach (var a in attendances)
        {
            if (index < 0)
            {
                break;
            }
            
            if (a.Status == AttendanceStatus.Absent)
            {
                if (index == 0)
                {
                    attendance = a;
                    break;
                }
                else
                {
                    index--;
                }
            }
        }

        try
        {
            lesson = attendance?.Lesson;

            string type;
            if (attendance.AbsenceType == null)
            {
                type = "Fravær";
            }
            else
            {
                type = attendance.AbsenceType.IsIncluded ? "Fravær" : "Godkendt fravær";
            }

            return (lesson.Date.ToString(), lesson.LessonNumber.ToString(), lesson.Team.Name, type);
        }
        catch (Exception e)
        {
            return ("", "", "", "");
        }
    }
}