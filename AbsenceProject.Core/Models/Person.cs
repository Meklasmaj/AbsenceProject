using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public abstract class Person
    {
        private readonly string _firstName;
        private readonly string _lastName;

        // Properties til at få adgang til at hente FirstName og LastName
        public string FirstName { get => _firstName; }
        public string LastName { get => _lastName; }
        public string FullName => $"{FirstName} {LastName}";

        // Constructor til at initialisere en Person med et fornavn og efternavn
        public Person(string firstName, string lastName)
        {
            _firstName = firstName;
            _lastName = lastName;   
        }
    }
}
