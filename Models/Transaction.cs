using System;

namespace BankXYZ.Models;

public class Transaction
{
    public int transactionID { get; set; }
    public int senderID { get; set; }
    public int receiverID { get; set; }
    public double amount { get; set; }

    public Transaction()
	{
	}
}
