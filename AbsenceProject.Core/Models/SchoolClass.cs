using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class SchoolClass
    {
        private readonly int _schoolClassID;
        private readonly string _name;
        private readonly int _startYear;

        // Constructor til at initialisere en SchoolClass med et schoolClassID, name og year
        public SchoolClass(int schoolClassID, string name, int startYear)
        {
            _schoolClassID = schoolClassID;
            _name = name;
            _startYear = startYear;
        }

        // Metoder til KUN at hente private felter
        public int SchoolClassID()
        {
            return _schoolClassID;
        }
        public string Name()
        {
            return _name;
        }
        public int StartYear()
        {
            return _startYear;
        }
    }
}
