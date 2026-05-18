using AuthService.Dtos;
using AuthService.Entities;

namespace AuthService.Mapping;

public static class UserMapper
{
    public static UserResponseDto ToResponseDto(this User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Role = user.Role
    };

    public static AdminUserResponseDto ToAdminResponseDto(this User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        Role = user.Role,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt
    };
}
