using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Models
{
    public class Student
    {
        private int _studentID;
        private SchoolClass? _schoolClass;

        public Student(int studentID, SchoolClass? schoolClass)
        {
            _studentID = studentID;
            _schoolClass = schoolClass;
        }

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
