using BankXYZ.Interfaces;
using BankXYZ.Models;

namespace BankXYZ.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;

    public TransactionService(ITransactionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Transaction>> GetAllTransactions()
    {
        var transactions = await _repository.GetAllAsync();
        return transactions;
    }

    public async Task<Transaction> GetTransaction(int id)
    {
        var transaction = await _repository.FindAsync(id);
        return transaction;
    }

    public async Task Add(Transaction transaction)
    {
       await _repository.AddTransaction(transaction);
    }

    public async Task<bool> Delete(int id)
    {
      var transaction = await _repository.FindAsync(id);
      if (transaction == null)
       {
        return false;
       }

      return await _repository.RemoveTransaction(transaction);
    }

    public async Task<bool> Update(int id, Transaction transaction)
    {
        if (id != transaction.transactionID)
        {
            return false;
        }

        return await _repository.UpdateTransaction(transaction);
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
