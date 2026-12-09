using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class AbsenceType
    {
        // Private variabler til at holde styr på AbsenceTypeId, Name og IsIncluded
        private readonly int _absenceTypeId;
        private string _name = string.Empty;
        private bool _isIncluded = false;

        // Constructor til at initialisere en AbsenceType med et absenceTypeId, name og isIncluded
        public AbsenceType(int absenceTypeId, string name, bool isIncluded)
        {
            _absenceTypeId = absenceTypeId;
            Name = name;
            IsIncluded = isIncluded;
        }

        public int AbsenceTypeId => _absenceTypeId;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be null or whitespace.", nameof(value));
                }
                _name = value;
            }
        }
        public bool IsIncluded
        {
            get => _isIncluded;
            set => _isIncluded = value;
        }
    }
}
