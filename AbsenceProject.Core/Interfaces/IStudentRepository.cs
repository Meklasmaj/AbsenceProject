using AbsenceProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Interfaces
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        List<Student> GetByClassName(string className);
        List<Student> SearchByName(string searchText);
        List<Student> GetForMentor(); // Kun elever, som den indloggede medarbejder er mentor for
    }
}
