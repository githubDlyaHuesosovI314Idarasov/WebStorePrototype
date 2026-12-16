using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WebStorePrototype.Server.Features.Keycloak.Commands;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Keycloak.Response;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Base.Publishers;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;
using Xunit;

namespace WebStorePrototype.Tests.Features
{
    public class ConfirmPhoneChangeHandlerTests
    {
        private readonly Mock<IVerificationService> _verification = new();
        private readonly Mock<IKeycloakPhoneService> _phoneService = new();
        private readonly Mock<INotificationPublisher> _notifier = new();
        private readonly Mock<IMediator> _mediator = new();

        private ConfirmPhoneChangeHandler CreateHandler()
            => new(_verification.Object, _phoneService.Object, _notifier.Object, _mediator.Object,
                NullLogger<ConfirmPhoneChangeHandler>.Instance);

        [Fact]
        public async Task InvalidCode_IsRejected_BeforeTouchingKeycloak()
        {
            _verification
                .Setup(v => v.ConfirmAsync(It.IsAny<String>(), VerificationPurpose.Phone, It.IsAny<String>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ConfirmStatus.Invalid, null));

            var result = await CreateHandler().Handle(new("user-1", "123456"), CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal("INVALID_CODE", result.Error!.Code);
            _phoneService.Verify(p => p.ChangePhoneNumberAsync(It.IsAny<ChangePhoneNumberSpiRequest>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.Empty(_mediator.Invocations);
        }

        [Fact]
        public async Task TooManyAttempts_IsReported_AndKeycloakIsNotCalled()
        {
            _verification
                .Setup(v => v.ConfirmAsync(It.IsAny<String>(), VerificationPurpose.Phone, It.IsAny<String>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ConfirmStatus.TooManyAttempts, null));

            var result = await CreateHandler().Handle(new("user-1", "123456"), CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal("TOO_MANY_ATTEMPTS", result.Error!.Code);
            _phoneService.Verify(p => p.ChangePhoneNumberAsync(It.IsAny<ChangePhoneNumberSpiRequest>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
