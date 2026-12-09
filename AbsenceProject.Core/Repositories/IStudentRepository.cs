using AbsenceProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Repositories
{
    public interface IStudentRepository : IGenericRepository<Student>
    {
        List<Student> GetByClassName(string className);
        List<Student> SearchByName(string searchText);
    }
}
