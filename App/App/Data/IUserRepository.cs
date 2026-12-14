using App.Models;

namespace App.Data
{
    public interface IUserRepository : IRepository<User>
    {
        User GetByEmail(string email);
    }
}
