using community_api.Data;
using community_api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace community_api.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly CommunityContext _context;

    public UserController(CommunityContext context)
    {
        _context = context;
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLower();
    }

    // POST /api/users — Register
    [HttpPost]
    public IActionResult Register([FromBody] RegisterRequest req)
    {
        if (_context.Users.Any(u => u.Username == req.Username))
            return BadRequest("Username already taken.");

        var user = new User
        {
            Username = req.Username,
            Password = HashPassword(req.Password),
            Email = req.Email
        };
        _context.Users.Add(user);
        _context.SaveChanges();
        return Ok(new { user.UserId, user.Username, user.Email });
    }

    // POST /api/users/login — Login
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        var hashed = HashPassword(req.Password);
        var user = _context.Users.FirstOrDefault(u => u.Username == req.Username && u.Password == hashed);
        if (user == null)
            return Unauthorized("Invalid username or password.");

        return Ok(new { user.UserId, user.Username });
    }

    // PUT /api/users/{id} — Update
    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] UpdateUserRequest req)
    {
        var user = _context.Users.Find(id);
        if (user == null) return NotFound();

        if (!string.IsNullOrWhiteSpace(req.Username)) user.Username = req.Username;
        if (!string.IsNullOrWhiteSpace(req.Email)) user.Email = req.Email;
        if (!string.IsNullOrWhiteSpace(req.Password)) user.Password = HashPassword(req.Password);

        _context.SaveChanges();
        return Ok(new { user.UserId, user.Username, user.Email });
    }

    // DELETE /api/users/{id} — Delete
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null) return NotFound();

        _context.Users.Remove(user);
        _context.SaveChanges();
        return NoContent();
    }
}

public record RegisterRequest(string Username, string Password, string Email);
public record LoginRequest(string Username, string Password);
public record UpdateUserRequest(string? Username, string? Password, string? Email);
