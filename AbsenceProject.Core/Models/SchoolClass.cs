using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class SchoolClass
    {
        private readonly int _schoolClassId;
        private string _name = string.Empty;
        private int _startYear;
        private readonly int _educationId;


        // Properties til at få adgang til at hente SchoolClassId, Name, StartYear
        public int SchoolClassId { get => _schoolClassId; }
        public string Name 
        { 
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be null or whitespace.");
                }
                _name = value;
            }
        }
        public int StartYear
        { 
            get => _startYear;
            set
            {
                if(value < 2000 || value > DateTime.Now.Year)
                {
                    throw new ArgumentException("Start year must be between 2000 and the current year.");
                }
                _startYear = value;
            }
        }
        public int EducationId => _educationId;

        // Constructor til at initialisere en SchoolClass med et schoolClassId, name og year
        public SchoolClass(int schoolClassId, string name, int startYear, int educationId)
        {
            _schoolClassId = schoolClassId;
            _educationId = educationId;
            Name = name;
            StartYear = startYear;
        }                
    }
}
