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
        private readonly int _studentId;
        public int StudentId { get => _studentId; }

        // Variabel og Properties lessonId
        private readonly int _lessonId;
        public int LessonId { get => _lessonId; }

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

        // Variabel og Properties AbsencePercent
        private double? _absencePercent;
        public double? AbsencePercent {
            get => _absencePercent;
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentException("Percentage can't be less than 0 or higher than 100.", nameof(value));
                }
                _absencePercent = value;
            }
        }

        // Variabel og Properties AbsenceType
        private AbsenceType? _absenceType;
        public AbsenceType? AbsenceType {
            get => _absenceType;
            set => _absenceType = value;
        }

        // Constructor til at initialisere Attendace med AttendenceId, StudentId, LessonId, AttendanceStatus, AbsencePercent og AbsenceType
        public Attendance(int attendanceId, int studentId, int lessonId, AttendanceStatus status, double? absencePercent, AbsenceType? absenceType = null)
        {
            _attendanceId = attendanceId;
            _studentId = studentId;
            _lessonId = lessonId;
            AbsencePercent = absencePercent;
            Status = status;
            AbsenceType = absenceType;
        }
    }
}
