using BankXYZ.Data;
using BankXYZ.Interfaces;
using BankXYZ.Models;
using Microsoft.EntityFrameworkCore;

namespace BankXYZ.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankContext _context;

        public AccountRepository(BankContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Account>> GetAllAsync()
        {
            return await _context.Accounts.ToListAsync();
        }
        public async Task<Account?> FindAsync(int id)
        {
            return await _context.Accounts.FindAsync(id);
        }

        public async Task AddAccount(Account account)
        {
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> RemoveAccount(Account account)
        {
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAccount(Account account)
        {
            var existing = await _context.Accounts
                .FindAsync(account.accountID);

            if (existing == null)
            {
                return false;
            }

            _context.Entry(existing).CurrentValues.SetValues(account);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}

