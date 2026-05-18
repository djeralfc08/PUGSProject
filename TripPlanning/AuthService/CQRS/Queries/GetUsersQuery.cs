using AuthService.Dtos;
using MediatR;

namespace AuthService.CQRS.Queries;

public class GetUsersQuery : IRequest<List<AdminUserResponseDto>>
{
}
