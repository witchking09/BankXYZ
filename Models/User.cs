using System;

namespace BankXYZ.Models;

public class User
{
	public int userID { get; set; } = 0;
    public string firstname { get; set; } = string.Empty;
    public string lastname { get; set; } = string.Empty;
    public string password { get; set; } = string.Empty;

    public User()
	{
	}
}
