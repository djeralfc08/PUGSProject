using AuthService.CQRS.Commands;
using AuthService.Data;
using AuthService.Dtos;
using AuthService.Entities;
using AuthService.Enums;
using AuthService.Mapping;
using AuthService.Services.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Handlers;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, UserResponseDto>
{
    private readonly AuthDbContext _db;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(AuthDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email, cancellationToken))
            throw new InvalidOperationException("A user with this email already exists.");

        var user = new User
        {
            Name = request.Name.Trim(),
            Email = email,
            Role = UserRole.User,
            IsActive = true
        };

        user.PasswordHash = _passwordHasher.Hash(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        return user.ToResponseDto();
    }
}
