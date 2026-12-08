using SwiftCart.UserService.Entities;

namespace SwiftCart.UserService.Services;

public interface ITokenService
{
    string CreateToken(User user);
}