using BankXYZ.Interfaces;
using BankXYZ.Models;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _service;
    private readonly HttpClient _httpClient;
    public TransactionsController(ITransactionService service, HttpClient httpClient)
    {
        _service = service;
        _httpClient = httpClient;
    }

    // GET: api/Transaction
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Transaction>>> GetTransaction()
    {
        var transactions = await _service.GetAllTransactions();
        return Ok(transactions);
    }

    // GET: api/Transaction/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Transaction>> GetTransaction(int id)
    {
        var transaction = await _service.GetTransaction(id);

        if (transaction == null)
        {
            return NotFound();
        }

        return transaction;
    }

    // PUT: api/Transaction/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTransaction(int id, Transaction transaction)
    {
        if (id != transaction.transactionID)
        {
            return BadRequest();
        }

        var updated = await _service.Update(id, transaction);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/Transaction
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Transaction>> PostTransaction(Transaction transaction)
    {
        _service.Add(transaction);
        await _httpClient.PostAsJsonAsync(
             "https://localhost:7071/",
             transaction);

        return CreatedAtAction("GetTransaction", new { id = transaction.transactionID }, transaction);
    }

    // DELETE: api/Transaction/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransaction(int id)
    {
        await _service.Delete(id);

        return NoContent();
    }
}
