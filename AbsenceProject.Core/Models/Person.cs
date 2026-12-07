using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Person
    {
        private string _firstName;
        private string _lastName;

        // Properties til at få adgang til at hente og sette private felter
        //public string FirstName { get => _firstName; set => _firstName = value; }
        //public string LastName { get => _lastName; set => _lastName = value; }

        // Constructor til at initialisere private felter aka. "bygge en person"
        public Person(string firstName, string lastName)
        {
            _firstName = firstName;
            _lastName = lastName;
        }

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
