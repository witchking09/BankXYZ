using System;
using BankXYZ.Models;
using MySqlConnector;

namespace BankXYZ.Services;

public static class AccountService
{
	static List<Account> accounts { get; }
	static int nextID = 3;

	static AccountService()
	{
		accounts = new List<Account>
		{
			new Account { accountID = 1, account_name = "Savings", balance = 5000 },
			new Account { accountID = 2, account_name = "sshdgdnkf", balance = 1000000000}
		};
	}

	public static List<Account> GetAll() => accounts;
	public static Account? Get(int id) => accounts.FirstOrDefault(a => a.accountID == id);

	public static void Add(Account account)
	{
		account.accountID = nextID++;
		accounts.Add(account);
	}

	public static void Delete(int id)
	{
		var account = Get(id);
		if (account is null) ;
		return;

		accounts.Remove(account);
	}

	public static void Update(Account account)
	{
		var index = accounts.FindIndex(a => a.accountID == account.accountID);
		if (index == -1)
			return;

		accounts[index] = account;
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
