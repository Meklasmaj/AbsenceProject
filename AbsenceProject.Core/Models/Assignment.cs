namespace AbsenceProject.Core.Models
{
    public class Assignment
    {
        // Private variabler til at holde styr på AssignmentId, Title og Workload
        private readonly int _assignmentId;
        private string _title = string.Empty;
        private double _workload;

        // Constructor til at initialisere en Assignment
        public Assignment(int assignmentId, string title, double workload)
        {
            _assignmentId = assignmentId;
            Title = title;
            Workload = workload;
        }

        // Properties til at få adgang til variablerne
        public int AssignmentId => _assignmentId;

        public string Title
        {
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

        public double Workload
        {
            get => _workload;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Workload cannot be negative.");
                }
                _workload = value;
            }
        }
    }
}
