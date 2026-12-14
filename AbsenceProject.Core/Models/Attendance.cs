using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Attendance
    {
        // Variabel og Properties attendanceId
        private readonly int _attendanceId;
        public int AttendanceId { get => _attendanceId; }
        
        // Variabel og Properties studentId
        private readonly Student _student;
        public Student Student { get => _student; }

        // Variabel og Properties lessonId
        private readonly Lesson _lesson;
        public Lesson Lesson { get => _lesson; }

        // Variabel og Properties AttendanceStatus
        private AttendanceStatus _status;
        public AttendanceStatus Status
        { 
            get => _status;
            set
            {
                if (!Enum.IsDefined(value))
                {
                    throw new ArgumentException("Invalid attendance status.", nameof(value));
                }
                _status = value;
            }
        }

        // Variabel og Properties AbsenceRate
        private double? _absenceRate;
        public double? AbsenceRate {
            get => _absenceRate;
            set
            {
                if (value < 0 || value > 1)
                {
                    throw new ArgumentException("Absence rate can't be less than 0 or higher than 1.", nameof(value));
                }
                _absenceRate = value;
            }
        }

        // Variabel og Properties AbsenceType
        private AbsenceType? _absenceType;
        public AbsenceType? AbsenceType {
            get => _absenceType;
            set => _absenceType = value;
        }

        // Constructor til at initialisere Attendace med AttendenceId, StudentId, LessonId, AttendanceStatus, AbsenceRate og AbsenceType
        public Attendance(int attendanceId, Student student, Lesson lesson, AttendanceStatus status, double? absenceRate, AbsenceType? absenceType = null)
        {
            _attendanceId = attendanceId;
            _student = student;
            _lesson = lesson;
            AbsenceRate = absenceRate;
            Status = status;
            AbsenceType = absenceType;
        }
    }
}
