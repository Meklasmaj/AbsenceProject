using AbsenceProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace AbsenceProject.Test.ModelsTest
{  
    [TestClass]
    public class StudentTests
    {       
        [TestMethod]
        public void InitializeStudent_WhenSchoolClassIsNull_CreatesStudent()
        {
            //Arange
            string firstName = "Joachim";
            string lastName = "Pedersen";
            int studentId = 5;

            //Act
            Student student = new Student(firstName, lastName, studentId);

            //Assert
            Assert.AreEqual(firstName, student.FirstName);
            Assert.AreEqual(lastName, student.LastName);
            Assert.AreEqual(studentId, student.StudentId);
            Assert.IsNull(student.SchoolClass);
        }

        [TestMethod]
        public void InitializeStudent_WhenAllInformationIsProvided_CreatesStudent()
        {
            //Arange
            string firstName = "Joachim";
            string lastName = "Pedersen";
            int studentId = 5;

            Education stx = new Education(1, "STX", new DateOnly(2026, 1, 1), new DateOnly(2028, 1, 1));
            SchoolClass schoolClass = new SchoolClass(1, "1.a", 2026, stx);

            //Act
            Student student = new Student(firstName, lastName, studentId, schoolClass);

            //Assert
            Assert.AreEqual(firstName, student.FirstName);
            Assert.AreEqual(lastName, student.LastName);
            Assert.AreEqual(studentId, student.StudentId);
            Assert.AreEqual(schoolClass, student.SchoolClass);
        }
    }
}
    
