using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Employee(string firstName, string lastName, int employeeID) : Person(firstName, lastName)
    {
        private readonly int _employeeID = employeeID;

        public int EmployeeID()
        {
            return _employeeID;
        }
    }
}
