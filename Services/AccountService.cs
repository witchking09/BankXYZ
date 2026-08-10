using BankXYZ.Interfaces;
using BankXYZ.Models;

namespace BankXYZ.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _repository;

    public AccountService(IAccountRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Account>> GetAllAccounts()
    {
        var accounts = await _repository.GetAllAsync();
        return accounts;
    }

    public async Task<Account> GetAccount(int id)
    {
        var account = await _repository.FindAsync(id);
        return account;
    }

    public async Task Add(Account account)
    {
        await _repository.AddAccount(account);
    }

    public async Task<bool> Delete(int id)
    {
        var account = await _repository.FindAsync(id);
        if (account == null)
        {
            return false;
        }

        return await _repository.RemoveAccount(account);
    }

    public async Task<bool> Update(int id, Account account)
    {
        if (id != account.accountID)
        {
            return false;
        }

        return await _repository.UpdateAccount(account);
    }

    /* public static void deposit(double amount)
	{
		balance = balance + amount;
	}

	public static void withdraw(double amount)
	{
		balance = balance - amount;
 	} */
}
