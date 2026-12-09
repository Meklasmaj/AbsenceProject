using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class Subject
    {
        // Variabler og properties
        private readonly int _subjectId;
        public int SubjectId => _subjectId;
        
        private string _title = string.Empty;
        public string Title {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Title cannot be null or whitespace.", nameof(value));
                }
                _title = value;
            }
        }

        private string _level = string.Empty;
        public string Level { 
            get => _level;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Level cannot be null or whitespace.", nameof(value));
                }
                _level = value;
            }
        }

        // Constructor til at initialisere en Subject med et subjectId, title og level
        public Subject(int subjectId, string title, string level)
        {
            _subjectId = subjectId;
            Title = title;
            Level = level;
        }
    }
}
