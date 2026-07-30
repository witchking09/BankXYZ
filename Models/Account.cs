using System;

namespace BankXYZ.Models;

public class Account
{
	public int accountID { get; set; }
	public String account_name { get; set; }
	public int ownerID { get; set; }
	public double balance { get; set; }

    public Account()
	{
	}
}
