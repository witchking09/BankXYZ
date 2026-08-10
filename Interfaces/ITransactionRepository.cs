using BankXYZ.Models;

namespace BankXYZ.Interfaces
{
    public interface ITransactionRepository
    {
        public Task<IEnumerable<Transaction>> GetAllAsync();
        public Task<Transaction> FindAsync(int id);
        public Task AddTransaction(Transaction transaction);
        public Task<bool> RemoveTransaction(Transaction transaction);
        public Task<bool> UpdateTransaction(Transaction transaction);

    }
}
