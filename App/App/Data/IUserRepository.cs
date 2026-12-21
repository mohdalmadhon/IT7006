using App.Models;

namespace App.Data
{
    // User repository with the extra lookup needed for login
    public interface IUserRepository : IRepository<User>
    {
        User GetByEmail(string email);
    }
}
