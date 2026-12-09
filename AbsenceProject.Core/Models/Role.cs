using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class Role
    {
        // Variabler og properties
        private readonly int _roleId;
        public int RoleId => _roleId;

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

        // Constructor til at initialisere en Role med et roleId og title
        public Role(int roleId, string title)
        {
            _roleId = roleId;
            Title = title;
        }
    }
}
