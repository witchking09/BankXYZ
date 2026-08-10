using BankXYZ.Models;

namespace BankXYZ.Interfaces
{
    public interface IUserRepository
    {
        public Task<IEnumerable<User>> GetAllAsync();
        public Task<User> FindAsync(int id);
        public Task AddUser(User user);
        public Task<bool> RemoveUser(User user);
        public Task<bool> UpdateUser(User user);
    }
}
