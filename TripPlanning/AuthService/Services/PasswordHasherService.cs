using AuthService.Entities;
using AuthService.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace AuthService.Services;

public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(User user, string password) =>
        _hasher.HashPassword(user, password);

    public bool Verify(User user, string password, string passwordHash) =>
        _hasher.VerifyHashedPassword(user, passwordHash, password)
            != PasswordVerificationResult.Failed;
}
