using RollPlayREST.Models;

namespace RollPlayREST.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        User? GetByUsername(string username);
    }
}
