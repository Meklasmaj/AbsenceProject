using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class Team
    {
        private readonly int _teamID;
        private readonly string _name;
        private readonly int _year;

        // Constructor til at initialisere et Team med et teamID, name og year
        public Team(int teamID, string name, int year)
        {
            _teamID = teamID;
            _name = name;
            _year = year;
        }
        
        // Metoder til KUN at hente private felter
        public int TeamID()
        {
            return _teamID;
        }
        public string Name()
        {
            return _name;
        }
        public int Year()
        {
            return _year;
        }
    }
}
