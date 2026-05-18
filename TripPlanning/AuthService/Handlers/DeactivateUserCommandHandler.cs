using AuthService.CQRS.Commands;
using AuthService.Data;
using AuthService.Dtos;
using AuthService.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Handlers;

public class DeactivateUserCommandHandler : IRequestHandler<DeactivateUserCommand, AdminUserResponseDto>
{
    private readonly AuthDbContext _db;

    public DeactivateUserCommandHandler(AuthDbContext db)
    {
        _db = db;
    }

    public async Task<AdminUserResponseDto> Handle(DeactivateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        if (!user.IsActive)
            throw new InvalidOperationException("User is already deactivated.");

        user.IsActive = false;
        await _db.SaveChangesAsync(cancellationToken);

        return user.ToAdminResponseDto();
    }
}
