namespace AbsenceProject.Core.Models
{
    public class Education
    {
        // Variabler og properties
        private readonly int _educationId;
        public int EducationId => _educationId;

        private readonly string _type;
        public string Type => _type;

        private readonly DateOnly _startDate;
        public DateOnly StartDate => _startDate;

        private DateOnly _endDate;
        public DateOnly EndDate {
            get => _endDate;
            set
            {
                if (value < _startDate)
                {
                    throw new ArgumentException("End date cannot be earlier than start date.");
                }
                else if(value > _startDate.AddDays(1))
                {
                    throw new ArgumentException("End date cannot be tomorrow.");
                }
                _endDate = value;
            }
        }

        // Constructor til at initialisere en Education med et educationId, type, startDate og endDate
        public Education(int educationId, string type, DateOnly startDate, DateOnly endDate)
        {
            _educationId = educationId;
            _type = type;
            _startDate = startDate;
            _endDate = endDate;
        }
    }
}