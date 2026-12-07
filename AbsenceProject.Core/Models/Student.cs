using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Student : Person
    {
        private readonly int _studentID;
        private readonly SchoolClass? _schoolClass;

        // Properties til at få adgang til at hente og sette StudentID og SchoolClass
        //public int StudentID { get => _studentID; set => _studentID = value; }
        //public SchoolClass? SchoolClass { get => _schoolClass; set => _schoolClass = value; }

        // Constructor til at initialisere en student med et studentID
        public Student(string firstName, string lastName, int studentID) : base(firstName, lastName)
        {
            _studentID = studentID;
        }

        // Constructor til at initialisere en student med et studentID og en skoleklasse
        public Student(string firstName, string lastName, int studentID, SchoolClass? schoolClass) : base(firstName, lastName)
        {
            _studentID = studentID;
            _schoolClass = schoolClass;
        }

        // Metoder til kun at hente og returnere StudentID og SchoolClass
        public int StudentID()
        {
            return _studentID;
        }

        public SchoolClass? SchoolClass()
        {
            return _schoolClass;
        }
    }
}
