using BankXYZ.Interfaces;
using BankXYZ.Models;
using Microsoft.AspNetCore.Mvc;

namespace BankXYZ.Controllers;

[ApiController]
[Route("[controller]")]

public class AccountController : ControllerBase
{
    private readonly IAccountService _service;
    private readonly HttpClient _httpClient;
    public AccountController(IAccountService service, HttpClient httpClient)
    {
        _service = service;
        _httpClient = httpClient;
    }

    // GET: api/Transaction
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Account>>> GetAccount()
    {
        var accounts = await _service.GetAllAccounts();
        return Ok(accounts);
    }

    // GET: api/Transaction/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Account>> GetAccount(int id)
    {
        var account = await _service.GetAccount(id);

        if (account == null)
        {
            return NotFound();
        }

        return account;
    }

    // PUT: api/Transaction/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAccount(int id, Account account)
    {
        if (id != account.accountID)
        {
            return BadRequest();
        }

        var updated = await _service.Update(id, account);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/Transaction
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Account>> PostAccount(Account account)
    {
        _service.Add(account);
        await _httpClient.PostAsJsonAsync(
             "https://localhost:7071/",
             account);

        return CreatedAtAction("GetAccount", new { id = account.accountID }, account);
    }

    // DELETE: api/Transaction/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        await _service.Delete(id);

        return NoContent();
    }
}
