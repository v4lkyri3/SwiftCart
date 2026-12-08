using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SwiftCart.UserService.Services;
using SwiftCart.UserService.Data;
using SwiftCart.UserService.Models;
using SwiftCart.UserService.Entities;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly UserDbContext _db;
    private readonly IPasswordService _passwordService;
    private ITokenService _tokens;

    public UserController(UserDbContext db, IPasswordService passwordService, ITokenService tokens)
    {
        _db = db;
        _passwordService = passwordService;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if(await _db.Users.AnyAsync(x=> x.Email == email))
        {
            return Conflict(new {error = "Email already registerd!"});
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = _passwordService.Hash(request.Password),
            FullName = request.FullName.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Created($"/api/users/{user.Id}", new {user.Id,user.Email,user.FullName});
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(x=>x.Email == email);

        if(user is null || !_passwordService.Verify(user.PasswordHash, request.Password))
            return Unauthorized( new {error = "Invalid email or Password!"});

        return Ok(new {accessToken = _tokens.CreateToken(user), tokenType="Bearer"});    
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(
            new
            {
                id = User.FindFirst("sub")?.Value,
                email = User.FindFirst("email")?.Value
            }
        );
    }
}