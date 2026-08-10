using BankXYZ.Models;

namespace BankXYZ.Interfaces
{
    public interface IAccountRepository
    {
        public Task<IEnumerable<Account>> GetAllAsync();
        public Task<Account> FindAsync(int id);
        public Task AddAccount(Account account);
        public Task<bool> RemoveAccount(Account account);
        public Task<bool> UpdateAccount(Account account);
    }
}
