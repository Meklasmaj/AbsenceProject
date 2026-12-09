using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class Subject
    {
        // Variabler og properties
        private readonly int _subjectId;
        public int SubjectId => _subjectId;
        
        private string _title;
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

        private string _level;
        public string Level { 
            get => _level;
            set => _level = value;
        }

        // Constructor til at initialisere en Subject med et subjectId, title og level
        public Subject(int subjectId, string title, string level)
        {
            _subjectId = subjectId;
            _title = title;
            _level = level;
        }
    }
}
