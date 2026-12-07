using FluentValidation;
using WebStorePrototype.Server.Features.Keycloak.Commands;

namespace WebStorePrototype.Server.Models.Validators.Commands
{
    public sealed class ConfirmPhoneChangeCommandValidator : AbstractValidator<ConfirmPhoneChangeCommand>
    {
        public ConfirmPhoneChangeCommandValidator()
        {
            RuleFor(x => x.Code)
                .Matches(@"^\d{6}$").WithErrorCode("INVALID_CODE_FORMAT").WithMessage("The code must be a 6-digit number.");
        }
    }
}
