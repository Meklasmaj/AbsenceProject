using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Student : Person
    {
        // Variabel og Properties til at holde styr på studentId
        private readonly int _studentId;
        public int StudentId => _studentId;

        // Variabel og Properties til at holde styr på SchoolClass
        private SchoolClass? _schoolClass;
        public SchoolClass? SchoolClass { 
            get => _schoolClass; 
            set => _schoolClass = value; 
        }

        // Constructor til at initialisere en student med et studentId og en skoleklasse (alternativt null)
        public Student(string firstName, string lastName, int studentId, SchoolClass? schoolClass = null) : base(firstName, lastName)
        {
            _studentId = studentId;
            _schoolClass = schoolClass;
        }

    }
}
