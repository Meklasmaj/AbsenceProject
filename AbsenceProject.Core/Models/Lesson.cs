using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AbsenceProject.Core.Models
{
    public class Lesson
    {
        // Private variabler til at holde styr på LessonId, TeamId, Date, StartTime, EndTime og LessonNumber
        private const double LessonLength = 1.5; // Lesson length in hours
        private readonly int _lessonId;
        private readonly int _teamId;
        private DateOnly _date;
        private TimeOnly _startTime;
        private TimeOnly _endTime;
        private int _lessonNumber;

        // Properties til at få adgang til variablerne
        public int LessonId => _lessonId;
        public int TeamId => _teamId;
        public DateOnly Date
        {
            get => _date;
            set => _date = value;
        }
        public TimeOnly StartTime
        {
            get => _startTime;
            set => _startTime = value;
        }
        public TimeOnly EndTime
        {
            get => _endTime;
            set {
                if(value < _startTime)
                {
                    throw new ArgumentException("End time cannot be earlier than start time.");
                }
                else if (value - _startTime > TimeSpan.FromHours(LessonLength))
                {
                    throw new ArgumentException($"End time cannot be more than {LessonLength} hours after start time.");
                }
                _endTime = value;
            }
        }
        public int LessonNumber
        {
            get => _lessonNumber;
            set => _lessonNumber = value;
        }

        // Constructor til at initialisere en Lesson
        public Lesson(int lessonId, int teamId, DateOnly date, TimeOnly startTime, TimeOnly endTime, int lessonNumber)
        {
            _lessonId = lessonId;
            _teamId = teamId;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            LessonNumber = lessonNumber;
        }
    }
}
