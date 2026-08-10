using BankXYZ.Models;
using Microsoft.AspNetCore.Mvc;
namespace BankXYZ.Interfaces
{
    public interface ITransactionService
    {
        public Task<IEnumerable<Transaction>> GetAllTransactions();
        public Task<Transaction> GetTransaction(int id);
        public Task Add(Transaction transaction);
        public Task<bool> Delete(int id);
        public Task<bool> Update(int id, Transaction transaction);
    }
}
