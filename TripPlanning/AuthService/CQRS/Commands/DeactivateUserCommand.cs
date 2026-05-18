using AuthService.Dtos;
using FluentValidation;
using MediatR;

namespace AuthService.CQRS.Commands;

public class DeactivateUserCommand : IRequest<AdminUserResponseDto>
{
    public int UserId { get; set; }
}

public class DeactivateUserCommandValidator : AbstractValidator<DeactivateUserCommand>
{
    public DeactivateUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("User id must be greater than zero.");
    }
}
