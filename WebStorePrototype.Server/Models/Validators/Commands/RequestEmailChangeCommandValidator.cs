using FluentValidation;
using System.ComponentModel.DataAnnotations;
using WebStorePrototype.Server.Features.Keycloak.Commands;

namespace WebStorePrototype.Server.Models.Validators.Commands
{
    public sealed class RequestEmailChangeCommandValidator : AbstractValidator<RequestEmailChangeCommand>
    {
        public RequestEmailChangeCommandValidator()
        {
            RuleFor(x => x.NewEmail)
            .Must(e => !String.IsNullOrWhiteSpace(e) && e.Trim().Length <= 254 && new EmailAddressAttribute().IsValid(e.Trim()))
            .WithErrorCode("INVALID_EMAIL")
            .WithMessage("Invalid email address.");
        }

    }
}
