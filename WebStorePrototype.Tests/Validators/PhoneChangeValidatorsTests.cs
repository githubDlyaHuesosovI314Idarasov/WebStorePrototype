using FluentValidation.TestHelper;
using WebStorePrototype.Server.Features.Keycloak.Commands;
using WebStorePrototype.Server.Models.Validators.Commands;
using Xunit;

namespace WebStorePrototype.Tests.Validators
{
    public class PhoneChangeValidatorsTests
    {
        private readonly ConfirmPhoneChangeCommandValidator _confirmValidator = new();

        [Theory]
        [InlineData("123456")]
        [InlineData("000000")]
        public void ConfirmCode_WithSixDigits_IsValid(String code)
        {
            var result = _confirmValidator.TestValidate(new ConfirmPhoneChangeCommand("user-1", code));

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData("12345")]
        [InlineData("1234567")]
        [InlineData("12345a")]
        [InlineData("")]
        public void ConfirmCode_WithWrongShape_IsInvalid_WithStableCode(String code)
        {
            var result = _confirmValidator.TestValidate(new ConfirmPhoneChangeCommand("user-1", code));

            result.ShouldHaveValidationErrorFor(x => x.Code)
                .WithErrorCode("INVALID_CODE");
        }

        [Theory]
        [InlineData("user@example.com")]
        [InlineData("first.last+tag@sub.example.org")]
        public void RequestEmail_WithValidAddress_IsValid(String email)
        {
            var validator = new RequestEmailChangeCommandValidator();

            var result = validator.TestValidate(new RequestEmailChangeCommand("user-1", email));

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData("not-an-email")]
        [InlineData("user@")]
        [InlineData("@example.com")]
        [InlineData("")]
        public void RequestEmail_WithInvalidAddress_IsRejected_WithStableCode(String email)
        {
            var validator = new RequestEmailChangeCommandValidator();

            var result = validator.TestValidate(new RequestEmailChangeCommand("user-1", email));

            result.ShouldHaveValidationErrorFor(x => x.NewEmail)
                .WithErrorCode("INVALID_EMAIL");
        }
    }
}
