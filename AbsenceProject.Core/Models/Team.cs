using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace AbsenceProject.Core.Models
{
    public class Team
    {
        private readonly int _teamId;
        private string _name;
        private int _startYear;

        // Properties til at få adgang til at hente TeamId og hente/sette Name, StartYear med ArgumentException ved Null eller WhiteSpace
        public int TeamId 
        { 
            get => _teamId;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be null or whitespace.", nameof(value));
                }
                _name = value;
            }
        }

        public int StartYear
        {
            get => _startYear;
            set
            {
                if (int.TryParse(value.ToString(), result: out _))
                {
                    throw new ArgumentException("Start year must be a valid integer.", nameof(value));
                }
                else if (value < 2000 || value > DateTime.Now.Year)
                {
                    throw new ArgumentException("Start year must be between 2000 and the current year.", nameof(value));
                }
                _startYear = value;
            }
        }

        // Constructor til at initialisere et Team med et teamID, name og year
        public Team(int teamId, string name, int startYear)
        {
            _teamId = teamId;
            _name = name;
            _startYear = startYear;
        }
    }
}
