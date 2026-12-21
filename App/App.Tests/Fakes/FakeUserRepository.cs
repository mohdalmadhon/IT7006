using System;
using System.Collections.Generic;
using System.Linq;
using App.Data;
using App.Models;

namespace App.Tests.Fakes
{
    // In-memory user repository used by the login tests
    public class FakeUserRepository : IUserRepository
    {
        public List<User> Users { get; } = new List<User>();

        public int GetByEmailCalls { get; private set; }

        public User GetById(Guid id)
        {
            return Users.FirstOrDefault(u => u.Id == id);
        }

        public User GetByEmail(string email)
        {
            GetByEmailCalls++;
            string wanted = email == null ? null : email.Trim();
            return Users.FirstOrDefault(u => string.Equals(u.Email, wanted, StringComparison.OrdinalIgnoreCase));
        }

        public List<User> GetAll()
        {
            return new List<User>(Users);
        }

        public void Add(User item)
        {
            Users.Add(item);
        }

        public void Update(User item)
        {
            int index = Users.FindIndex(u => u.Id == item.Id);
            if (index >= 0)
            {
                Users[index] = item;
            }
        }

        public void Delete(Guid id)
        {
            Users.RemoveAll(u => u.Id == id);
        }
    }
}
