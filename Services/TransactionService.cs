using System;
using BankXYZ.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace BankXYZ.Services;

public class TransactionService
{
    static List<Transaction> transactions { get; }
    static int nextID = 3;

    static TransactionService()
    {
        transactions = new List<Transaction>
        {
        };
    }

    public static List<Transaction> GetAll() => transactions;

    public static Transaction? Get(int id) => transactions.FirstOrDefault(t => t.transactionID == id);

    public static void Add(Transaction transaction)
    {
        transaction.transactionID = nextID++;
        transactions.Add(transaction);
    }

    public static void Delete(int id)
    {
        var transaction = Get(id);
        if (transaction is null)
            return;

        transactions.Remove(transaction);
    }

    public static void Update(Transaction transaction)
    {
        var index = transactions.FindIndex(t => t.transactionID == transaction.transactionID);
        if (index == -1)
            return;
        transactions[index] = transaction;
    }

    /* public bool hasSufficientFunds(int accountID, double amount) { return Account.balance >= amount; } */

    /* public void transferMoney(int senderID, int receiverID, double amount)
    {
        if(AccountService.Get(senderID) != null && AccountService.Get(receiverID) != null)
        {
            if(senderID == receiverID)
            {

            }else if (hasSufficientFunds(senderID, amount))
            {
                AccountService.Get(senderID).withdraw(amount);
                AccountService.Get(senderID).withdraw(amount);
                Add(Transaction);
            } else { return null; }
        }
        else { return null; }
    } */
}
