
using Microsoft.AspNetCore.Identity;
using SwiftCart.UserService.Entities;

namespace SwiftCart.UserService.Services;
public class PasswordService : IPasswordService
{

    private readonly PasswordHasher<User> _hasher = new();
    public string Hash(string password)
    {
        return _hasher.HashPassword(new User(), password).ToString();
    }

    public bool Verify(string passwordHash, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(new User(), passwordHash,providedPassword);
        return result != PasswordVerificationResult.Failed;
    }
}