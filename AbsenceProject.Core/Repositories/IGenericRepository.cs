using System;
using System.Collections.Generic;
using System.Text;

namespace AbsenceProject.Core.Repositories
{
    public interface IGenericRepository<T>
    {
        List<T> GetAll();
        T? GetById(int id);
        void Add(T item);
        void Remove(int id);
        void Update(T item);

    }
}
