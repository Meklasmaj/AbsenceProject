using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Person(string firstName, string lastName)
    {
        private readonly string _firstName = firstName;
        private readonly string _lastName = lastName;

        // Metoder til KUN at hente private felter
        public string FirstName()
        {
            return _firstName;
        }
        public string LastName()
        {
            return _lastName;
        }
    }
}
