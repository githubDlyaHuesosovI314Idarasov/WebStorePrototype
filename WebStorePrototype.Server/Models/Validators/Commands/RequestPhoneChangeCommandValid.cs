using FluentValidation;
using WebStorePrototype.Server.Features.Keycloak.Commands;

namespace WebStorePrototype.Server.Models.Validators.Commands
{
    public sealed class RequestPhoneNumberChangeCommandValidator : AbstractValidator<RequestPhoneChangeCommand>
    {
        public RequestPhoneNumberChangeCommandValidator()
        {
            RuleFor(x => x.NewPhoneNumber)
                .Must(BeE164Shaped)
                .WithErrorCode("INVALID_PHONE_NUMBER")
                .WithMessage("Invalid phone number.");
        }

        private static Boolean BeE164Shaped(String? value)
        {
            if (String.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            var trimmed = value.Trim();
            if (!trimmed.StartsWith('+') || trimmed.Length > 16)
            {
                return false;
            }

            return trimmed.Skip(1).All(Char.IsAsciiDigit);
        }
    }
}
