using System;
using BankXYZ.Models;

namespace BankXYZ.Services;

public static class UserService
{
	static List<User> users { get; }
	static int nextID = 3;

	static UserService()
	{
		users = new List<User>
		{
			new User {userID = 1, firstname = "Caner", lastname = "Öner", password = "12345"},
			new User {userID = 2, firstname = "JDghdfkn", lastname = "LMKlkgdfg", password = "12345"}
		};
	}

    public static List<User> GetAll() => users;

    public static User? Get(int id) => users.FirstOrDefault(u => u.userID == id);

    public static void Add(User user)
    {
        user.userID = nextID++;
        users.Add(user);
    }

    public static void Delete(int id)
    {
        var user = Get(id);
        if (user is null)
            return;

        users.Remove(user);
    }

    public static void Update(User user)
    {
        var index = users.FindIndex(u => u.userID == user.userID);
        if (index == -1)
            return;
        users[index] = user;
    }

}
