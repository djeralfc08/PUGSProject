using AuthService.Entities;

namespace AuthService.Services.Interfaces;

public interface IPasswordHasher
{
    string Hash(User user, string password);
    bool Verify(User user, string password, string passwordHash);
}
