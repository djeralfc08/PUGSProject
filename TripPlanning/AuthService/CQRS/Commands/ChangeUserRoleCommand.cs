using AuthService.Dtos;
using AuthService.Enums;
using FluentValidation;
using MediatR;

namespace AuthService.CQRS.Commands;

public class ChangeUserRoleCommand : IRequest<AdminUserResponseDto>
{
    public int UserId { get; set; }
    public UserRole Role { get; set; }
}

public class ChangeUserRoleCommandValidator : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User id must be greater than zero.");

        RuleFor(x => x.Role)
            .IsInEnum().WithMessage("Role is not valid.");
    }
}
