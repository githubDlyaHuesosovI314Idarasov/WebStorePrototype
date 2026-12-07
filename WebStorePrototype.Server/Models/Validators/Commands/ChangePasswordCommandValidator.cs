using FluentValidation;
using WebStorePrototype.Server.Features.Keycloak.Commands;

namespace WebStorePrototype.Server.Models.Validators.Commands
{
    public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.NewPassword)
                .NotEmpty().WithErrorCode("INVALID_PASSWORD").WithMessage("Password is required.")
                .MaximumLength(128).WithErrorCode("INVALID_PASSWORD").WithMessage("Password is too long");
        }
    }
}
