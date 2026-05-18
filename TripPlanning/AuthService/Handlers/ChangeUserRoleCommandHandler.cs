using AuthService.CQRS.Commands;
using AuthService.Data;
using AuthService.Dtos;
using AuthService.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Handlers;

public class ChangeUserRoleCommandHandler : IRequestHandler<ChangeUserRoleCommand, AdminUserResponseDto>
{
    private readonly AuthDbContext _db;

    public ChangeUserRoleCommandHandler(AuthDbContext db)
    {
        _db = db;
    }

    public async Task<AdminUserResponseDto> Handle(ChangeUserRoleCommand request, CancellationToken cancellationToken)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw new KeyNotFoundException("User not found.");

        user.Role = request.Role;
        await _db.SaveChangesAsync(cancellationToken);

        return user.ToAdminResponseDto();
    }
}
