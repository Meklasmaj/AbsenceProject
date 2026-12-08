using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class Team
    {
        private readonly int _teamId;
        private readonly string _name;
        private readonly int _startYear;

        // Constructor til at initialisere et Team med et teamID, name og year
        public Team(int teamId, string name, int startYear)
        {
            _teamId = teamId;
            _name = name;
            _startYear = startYear;
        }
        
        // Metoder til KUN at hente private felter
        public int TeamId()
        {
            return _teamId;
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
