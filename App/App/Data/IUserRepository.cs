using App.Models;

namespace App.Data
{
    /// <summary>
    /// User repository with the extra lookup needed for login.
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Returns the user with the given email, or null.
        /// </summary>
        User GetByEmail(string email);
    }
}
