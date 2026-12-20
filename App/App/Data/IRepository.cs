using System;
using System.Collections.Generic;

namespace App.Data
{
    /// <summary>
    /// Repository pattern: the standard operations every repository provides.
    /// </summary>
    public interface IRepository<T>
    {
        /// <summary>
        /// Returns the item with the given ID, or null.
        /// </summary>
        T GetById(Guid id);
        /// <summary>
        /// Returns every item.
        /// </summary>
        List<T> GetAll();
        /// <summary>
        /// Saves a new item.
        /// </summary>
        void Add(T item);
        /// <summary>
        /// Saves changes to an existing item.
        /// </summary>
        void Update(T item);
        /// <summary>
        /// Deletes the item with the given ID.
        /// </summary>
        void Delete(Guid id);
    }
}
