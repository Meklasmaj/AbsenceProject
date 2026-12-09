using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public abstract class Person
    {
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;

        // Properties til at få adgang til at hente FirstName og LastName
        public string FirstName { 
            get => _firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("First name cannot be null or whitespace.", nameof(value));
                }
                _firstName = value;
            }
        }
        public string LastName { 
            get => _lastName; 
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Last name cannot be null or whitespace.", nameof(value));
                }
                _lastName = value;
            }
        }
        public string FullName => $"{FirstName} {LastName}";

        // Constructor til at initialisere en Person med et fornavn og efternavn
        public Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }
    }
}
