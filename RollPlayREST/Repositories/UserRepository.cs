using RollPlayREST.Datas;
using RollPlayREST.Models;

namespace RollPlayREST.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly RollPlayDbContext _context;

        public UserRepository(RollPlayDbContext context)
        {
            _context = context;
        }

        public User? Get(int id)
        {
            throw new NotImplementedException();
        }

        public User? GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public IEnumerable<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User Add(User user)
        {
            if (GetByUsername(user.Username) != null)
            {
                throw new ArgumentException($"Username '{user.Username}' is already taken", nameof(user));
            }
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public User Update(int id, User o)
        {
            throw new NotImplementedException();
        }

        public User Remove(int id)
        {
            throw new NotImplementedException();
        }
    }
}
