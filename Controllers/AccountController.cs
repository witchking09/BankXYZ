using System;
using BankXYZ.Models;
using BankXYZ.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankXYZ.Controllers;

[ApiController]
[Route("[controller]")]

public class AccountController : ControllerBase
{
	public AccountController()
	{
	}

    [HttpGet]
    public ActionResult<List<Account>> GetAll() =>
    AccountService.GetAll();

    [HttpGet("{id}")]
    public ActionResult<Account> Get(int id)
    {
        var account = AccountService.Get(id);

        if (account == null)
            return NotFound();

        return account;
    }

    [HttpPost]
    public IActionResult Create(Account account)
    {
        AccountService.Add(account);
        return CreatedAtAction(nameof(Get), new { id = account.accountID }, account);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Account account)
    {
        if (id != account.accountID)
            return BadRequest();

        var existingAccount = AccountService.Get(id);
        if (existingAccount is null)
            return NotFound();

        AccountService.Update(account);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var account = AccountService.Get(id);

        if (account is null)
            return NotFound();

        AccountService.Delete(id);

        return NoContent();
    }
}
