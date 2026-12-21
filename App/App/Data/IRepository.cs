using System;
using System.Collections.Generic;

namespace App.Data
{
    // Repository pattern: the standard operations every repository provides
    public interface IRepository<T>
    {
        // Returns the item with the given ID, or null
        T GetById(Guid id);
        List<T> GetAll();
        void Add(T item);
        void Update(T item);
        void Delete(Guid id);
    }
}
