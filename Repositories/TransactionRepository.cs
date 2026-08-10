using BankXYZ.Data;
using BankXYZ.Interfaces;
using BankXYZ.Models;
using Microsoft.EntityFrameworkCore;

namespace BankXYZ.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly BankContext _context;
        public TransactionRepository(BankContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Transaction>> GetAllAsync()
        {
            return await _context.Transactions.ToListAsync();
        }
        public async Task<Transaction?> FindAsync(int id)
        {
            return await _context.Transactions.FindAsync(id);
        }

        public async Task AddTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> RemoveTransaction(Transaction transaction)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateTransaction(Transaction transaction)
        {
            var existing = await _context.Transactions
                .FindAsync(transaction.transactionID);

            if (existing == null)
            {
                return false;
            }

            _context.Entry(existing).CurrentValues.SetValues(transaction);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
