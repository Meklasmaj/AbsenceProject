using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using AbsenceProject.Core.Models;

namespace AbsenceProject.Test.ModelsTest
{
    // Oprettelse af en Example class, som kan bruges til tests. Dette gøres da Person er en abstract class.
    public class Example : Person
    {
        //Example constructor
        public Example(string firstName, string lastName)
        : base(firstName, lastName)
        {
        }
    }

    [TestClass]
    public class PersonTests
    {
        [TestMethod]
        public void InitializePerson_WhenGivenPassableFirstNameLastName_CreatesNewPerson()
        {
            //Arange
            string firstName = "Jakob";
            string lastName = "Jakobsen";

            //Act
            Person person = new Example(firstName, lastName);

            //Assert
            Assert.AreEqual(firstName, person.FirstName);
            Assert.AreEqual(lastName, person.LastName);
            Assert.AreEqual("Jakob Jakobsen", person.FullName);
        }

        [TestMethod]
        public void InitializePerson_WhenLastNameIsWhiteSpace_ThrowsArgumentException()
        {
            //Arange
            string firstName = "Jakob";
            string lastName = " ";

            //Act + Assert - kombineres, da testen allerede fejler i act og en seperate assert derfor ikke ville køre
            Assert.Throws<ArgumentException>(() => new Example(firstName, lastName));
        }

        [TestMethod]
        public void InitializePerson_WhenFirstNameIsWhiteSpace_ThrowsArgumentException()
        {
            //Arange
            string firstName = " ";
            string lastName = "Jakobsen";

            //Act + Assert
            Assert.Throws<ArgumentException>(() => new Example(firstName, lastName));
        }
    }
}
