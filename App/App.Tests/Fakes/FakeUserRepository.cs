using System;
using System.Collections.Generic;
using System.Linq;
using App.Data;
using App.Models;

namespace App.Tests.Fakes
{
    /// <summary>
    /// In-memory user repository used by the login tests.
    /// </summary>
    public class FakeUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new List<User>();

        public int GetByEmailCalls { get; private set; }

        /// <summary>
        /// Returns the user with the given ID.
        /// </summary>
        public User GetById(Guid id)
        {
            return Users.FirstOrDefault(u => u.Id == id);
        }

        /// <summary>
        /// Returns the user with the given email, ignoring case.
        /// </summary>
        public User GetByEmail(string email)
        {
            GetByEmailCalls++;
            string wanted = email == null ? null : email.Trim();
            return Users.FirstOrDefault(u => string.Equals(u.Email, wanted, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Returns every user.
        /// </summary>
        public List<User> GetAll()
        {
            return new List<User>(Users);
        }

        /// <summary>
        /// Adds a user.
        /// </summary>
        public void Add(User item)
        {
            Users.Add(item);
        }

        /// <summary>
        /// Replaces a user.
        /// </summary>
        public void Update(User item)
        {
            int index = Users.FindIndex(u => u.Id == item.Id);
            if (index >= 0)
            {
                Users[index] = item;
            }
        }

        /// <summary>
        /// Removes a user.
        /// </summary>
        public void Delete(Guid id)
        {
            Users.RemoveAll(u => u.Id == id);
        }
    }
}
