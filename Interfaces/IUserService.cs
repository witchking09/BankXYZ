using BankXYZ.Models;
using Microsoft.AspNetCore.Mvc;
namespace BankXYZ.Interfaces
{
    public interface IUserService
    {
        public Task<IEnumerable<User>> GetAllUsers();
        public Task<User> GetUser(int id);
        public Task Add(User user);
        public Task<bool> Delete(int id);
        public Task<bool> Update(int id, User user);
    }
}
