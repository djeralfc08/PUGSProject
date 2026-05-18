using AuthService.CQRS.Queries;
using AuthService.Data;
using AuthService.Dtos;
using AuthService.Mapping;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Handlers;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<AdminUserResponseDto>>
{
    private readonly AuthDbContext _db;

    public GetUsersQueryHandler(AuthDbContext db)
    {
        _db = db;
    }

    public async Task<List<AdminUserResponseDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _db.Users
            .OrderBy(u => u.Id)
            .ToListAsync(cancellationToken);

        return users.Select(u => u.ToAdminResponseDto()).ToList();
    }
}
