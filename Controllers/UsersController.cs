using BankXYZ.Interfaces;
using BankXYZ.Models;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;
    private readonly HttpClient _httpClient;
    public UsersController(IUserService service, HttpClient httpClient)
    {
        _service = service;
        _httpClient = httpClient;
    }

    // GET: api/User
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetUser()
    {
        var users = await _service.GetAllUsers();
        return Ok(users);
    }

    // GET: api/User/5
    [HttpGet("{id}")]
    public async Task<ActionResult<User>> GetUser(int id)
    {
        var user = await _service.GetUser(id);

        if (user == null)
        {
            return NotFound();
        }

        return user;
    }

    // PUT: api/User/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutUser(int id, User user)
    {
        if (id != user.userID)
        {
            return BadRequest();
        }

        var updated = await _service.Update(id, user);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/User
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<User>> PostUser(User user)
    {
        _service.Add(user);
        await _httpClient.PostAsJsonAsync(
             "https://localhost:7071/",
             user);

        return CreatedAtAction("GetUser", new { id = user.userID }, user);
    }

    // DELETE: api/User/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        await _service.Delete(id);

        return NoContent();
    }
}
