using BankXYZ.Models;

namespace BankXYZ.Interfaces
{
    public interface IAccountService
    {
        public Task<IEnumerable<Account>> GetAllAccounts();
        public Task<Account> GetAccount(int id);
        public Task Add(Account account);
        public Task<bool> Delete(int id);
        public Task<bool> Update(int id, Account account);

    }
}
