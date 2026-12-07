using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Employee : Person
    {
        private readonly int _employeeID;

        public Employee(string firstName, string lastName, int employeeID) : base(firstName, lastName)
        {
            _employeeID = employeeID;
        }

        public int EmployeeID()
        {
            return _employeeID;
        }
    }
}
