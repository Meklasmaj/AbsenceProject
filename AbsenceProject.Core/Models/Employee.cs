using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Employee : Person
    {
        private readonly int _employeeId;
        private readonly List<Role> _roles = new();

        public int EmployeeId { get => _employeeId; }
        public IReadOnlyList<Role> Roles => _roles; // Read-only property til at hente rolle-listen og forhindre ekstern modification

        public Employee(string firstName, string lastName, int employeeId) : base(firstName, lastName)
        {
            _employeeId = employeeId;
        }

        // Metode til at tilføje en rolle til en medarbejder
        public void AddRole(Role role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role), "Role cannot be null.");
            }
            if (_roles.Any(r => r.RoleId == role.RoleId)) return;
            if (!_roles.Contains(role))
            {
                _roles.Add(role);
            }
        }

        // Metode til at fjerne en rolle fra en medarbejder
        public void RemoveRole(Role role)
        {
            if (role == null)
            {
                throw new ArgumentNullException(nameof(role), "Role cannot be null.");
            }
            _roles.Remove(role);
        }
    }
}
