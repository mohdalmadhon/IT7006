using System;
using System.Collections.Generic;

namespace App.Data
{
    public interface IRepository<T>
    {
        T GetById(Guid id);
        List<T> GetAll();
        void Add(T item);
        void Update(T item);
        void Delete(Guid id);
    }
}
