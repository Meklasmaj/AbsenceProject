using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Employee : Person
    {
        private readonly int _employeeId;

        public int EmployeeId { get => _employeeId; }
        
        public Employee(string firstName, string lastName, int employeeId) : base(firstName, lastName)
        {
            _employeeId = employeeId;
        }
    }
}
