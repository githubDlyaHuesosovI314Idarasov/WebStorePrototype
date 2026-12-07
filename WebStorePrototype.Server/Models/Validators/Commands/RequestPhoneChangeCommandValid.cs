using FluentValidation;
using WebStorePrototype.Server.Features.Keycloak.Commands;

namespace WebStorePrototype.Server.Models.Validators.Commands
{
    public sealed class RequestPhoneNumberChangeCommandValidator : AbstractValidator<RequestPhoneChangeCommand>   
    {
        public RequestPhoneNumberChangeCommandValidator()
        {
            RuleFor(x => x.NewPhoneNumber)
                .Must(p => !String.IsNullOrWhiteSpace(p) && p.Trim().Length <= 15)
                .WithErrorCode("INVALID_PHONE_NUMBER")
                .WithMessage("Invalid phone number.");
        }
    }
}
