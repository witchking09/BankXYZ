using BankXYZ.Models;
using BankXYZ.Interfaces;

namespace BankXYZ.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
	public UserService(IUserRepository repository)
	{
        _repository = repository;
	}

    public async Task<IEnumerable<User>> GetAllUsers()
    {
        var transactions = await _repository.GetAllAsync();
        return transactions;
    }

    public async Task<User> GetUser(int id)
    {
        var user = await _repository.FindAsync(id);
        return user;
    }

    public async Task Add(User user)
    {
        await _repository.AddUser(user);
    }

    public async Task<bool> Delete(int id)
    {
        var user = await _repository.FindAsync(id);
        if (user == null)
        {
            return false;
        }

        return await _repository.RemoveUser(user);
    }

    public async Task<bool> Update(int id, User user)
    {
        if (id != user.userID)
        {
            return false;
        }

        return await _repository.UpdateUser(user);
    }
}
