using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class AbsenceType
    {
        // Private variabler til at holde styr på AbsenceTypeId, Name og IsIncluded
        private readonly int _absenceTypeId;
        private string _name;
        private bool _isIncluded;

        // Constructor til at initialisere en AbsenceType med et absenceTypeId, name og isIncluded
        public AbsenceType(int absenceTypeId, string name, bool isIncluded)
        {
            _absenceTypeId = absenceTypeId;
            _name = name;
            _isIncluded = isIncluded;
        }

        public int AbsenceTypeId => _absenceTypeId;
        public string Name
        {
            get => _name;
            set => _name = value;
        }
        public bool IsIncluded
        {
            get => _isIncluded;
            set => _isIncluded = value;
        }
    }
}
