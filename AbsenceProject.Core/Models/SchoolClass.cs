using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class SchoolClass
    {
        private readonly int _schoolClassId;
        private readonly string _name;
        private readonly int _startYear;

        // Properties til at få adgang til at hente SchoolClassId, Name, StartYear
        public int SchoolClassId { get => _schoolClassId; }
        public string Name { get => _name; }
        public int StartYear { get => _startYear; }

        // Constructor til at initialisere en SchoolClass med et schoolClassId, name og year
        public SchoolClass(int schoolClassId, string name, int startYear)
        {
            _schoolClassId = schoolClassId;
            _name = name;
            _startYear = startYear;
        }                
    }
}
