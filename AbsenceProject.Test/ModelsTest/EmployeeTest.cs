using AbsenceProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Test.ModelsTest
{
    [TestClass]
    public class EmployeeTests
    {
        [TestMethod]
        public void InitializeEmployee_WhenInformationIsProvided_CreatesEmployee()
        {
            //Arange
            string firstName = "Bjarne";
            string lastName = "Jensen";
            int employeeId = 9574;

            //Act
            Employee employee = new Employee(firstName, lastName, employeeId);

            //Assert
            Assert.AreEqual(firstName, employee.FirstName);
            Assert.AreEqual(lastName, employee.LastName);
            Assert.AreEqual(employeeId, employee.EmployeeId);
        }

        [TestMethod]
        public void AddRole_WhenEmployeeHasNoRoles_RoleAdded()
        {
            //Arange
            Role lærer = new Role(4, "Lærer");
            Employee frederik = new Employee("Frederik", "Bendtsen", 1);


            //Act
            frederik.AddRole(lærer);

            //Assert
            Assert.Contains(lærer, frederik.Roles);
            Assert.HasCount(1, frederik.Roles);
        }

        [TestMethod]
        public void AddRole_WhenEmployeeAlreadyHasTheRole_ReturnWithoutAddingRole()
        {
            //Arange
            Role lærer = new Role(4, "Lærer");
            Employee frederik = new Employee("Frederik", "Bendtsen", 1);
            frederik.AddRole(lærer);

            //Act
            frederik.AddRole(lærer);

            //Assert
            Assert.Contains(lærer, frederik.Roles);
            Assert.HasCount(1, frederik.Roles);
        }

        [TestMethod]
        public void AddRole_WhenRoleIsNull_ThrowsArgumentNullException()
        {
            //Arange
            Employee frederik = new Employee("Frederik", "Bendtsen", 1);

            //Act + Assert
            Assert.Throws<ArgumentNullException>(() => frederik.AddRole(null));
        }

        [TestMethod]
        public void RemoveRole_WhenRoleIsNull_ThrowsArgumentNullException()
        {
            //Arange
            Employee frederik = new Employee("Frederik", "Bendtsen", 1);

            //Act + Assert
            Assert.Throws<ArgumentNullException>(() => frederik.RemoveRole(null));
        }

        [TestMethod]
        public void RemoveRole_WhenEmployeeHasTheRole_RoleRemoved()
        {
            //Arange
            Role lærer = new Role(4, "Lærer");
            Role elev = new Role(3, "Elev");
            Employee frederik = new Employee("Frederik", "Bendtsen", 1);
            frederik.AddRole(lærer);

            //Act + Assert
            Assert.IsTrue(frederik.RemoveRole(lærer));
            Assert.IsFalse(frederik.RemoveRole(elev));           
        }

        [TestMethod]
        public void RemoveRole_WhenEmployeeHasTwoRoles_OnlyOneRoleRemoved()
        {
            //Arrange
            Role lærer = new Role(4, "Lærer");
            Role elev = new Role(3, "Elev");
            Employee frederik = new Employee("Frederik", "Bendtsen", 1);
            frederik.AddRole(lærer);
            frederik.AddRole(elev);

            //Act
            frederik.RemoveRole(elev);

            //Assert
            Assert.Contains(lærer, frederik.Roles);
            Assert.DoesNotContain(elev, frederik.Roles);
            Assert.HasCount(1, frederik.Roles);
        }
    }
}