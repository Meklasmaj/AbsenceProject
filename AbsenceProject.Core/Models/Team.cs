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
                    throw new ArgumentException("First name cannot be null or whitespace.", nameof(value));
                }
                _name = value;
            }
        }

        public int StartYear 
        {
            get => _startYear;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("First name cannot be null or whitespace.", nameof(value));
                }
                _startYear = value;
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
