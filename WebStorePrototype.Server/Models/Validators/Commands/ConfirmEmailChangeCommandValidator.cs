using FluentValidation;
using WebStorePrototype.Server.Features.Keycloak.Commands;

namespace WebStorePrototype.Server.Models.Validators.Commands
{
    public sealed class ConfirmEmailChangeCommandValidator : AbstractValidator<ConfirmEmailChangeCommand>
    {
        public ConfirmEmailChangeCommandValidator()
        {
            RuleFor(x => x.Code)
                .Matches(@"^\d{6}$").WithErrorCode("INVALID_CODE").WithMessage("Invalid or expired confirmation code.");

        }
    }
}
