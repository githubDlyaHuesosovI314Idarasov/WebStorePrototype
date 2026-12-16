using Microsoft.Extensions.Options;
using Moq;
using WebStorePrototype.Server.Features.Keycloak.Commands;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Base.Publishers;
using Xunit;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;

namespace WebStorePrototype.Tests.Features
{
    public class RequestPhoneChangeHandlerTests
    {
        private readonly Mock<IVerificationService> _verification = new();
        private readonly Mock<INotificationPublisher> _notifier = new();
        private readonly PhoneOptions _phoneOptions = new() { AllowedRegions = new[] { "UA" } };

        private RequestPhoneChangeHandler CreateHandler()
            => new(_verification.Object, _notifier.Object, Options.Create(_phoneOptions));

        [Fact]
        public async Task ValidMobileNumber_IsNormalizedToE164_AndCodeIsSent()
        {
            _verification
                .Setup(v => v.StartAsync(It.IsAny<String>(), VerificationPurpose.Phone, It.IsAny<String>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((StartStatus.Sent, "123456"));

            var result = await CreateHandler().Handle(new("user-1", "+380 (50) 123-45-67"), CancellationToken.None);

            Assert.True(result.IsSuccess);
            _verification.Verify(v => v.StartAsync("user-1", VerificationPurpose.Phone, "+380501234567", It.IsAny<CancellationToken>()), Times.Once);
            _notifier.Verify(n => n.SendSmsAsync(
                It.Is<Contracts.Profile.SendSmsMessage>(m => m.To == "+380501234567" && m.Template == "phone-change-code"),
                It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData("380501234567")]   // no leading '+'
        [InlineData("+38050123456")]   // too short
        [InlineData("+12025550123")]   // region not allowed
        [InlineData("")]
        [InlineData("   ")]
        public async Task InvalidNumber_IsRejected_WithoutSendingCode(String input)
        {
            var result = await CreateHandler().Handle(new("user-1", input), CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal("INVALID_PHONE_NUMBER", result.Error!.Code);
            _verification.Verify(v => v.StartAsync(
                It.IsAny<String>(), It.IsAny<VerificationPurpose>(), It.IsAny<String>(), It.IsAny<CancellationToken>()), Times.Never);
            _notifier.Verify(n => n.SendSmsAsync(It.IsAny<Contracts.Profile.SendSmsMessage>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Cooldown_ReturnsTooManyRequests()
        {
            _verification
                .Setup(v => v.StartAsync(It.IsAny<String>(), It.IsAny<VerificationPurpose>(), It.IsAny<String>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((StartStatus.Cooldown, null));

            var result = await CreateHandler().Handle(new("user-1", "+380501234567"), CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal("TOO_MANY_REQUESTS", result.Error!.Code);
        }

        [Fact]
        public async Task DailyLimit_ReturnsDailyLimitExceeded()
        {
            _verification
                .Setup(v => v.StartAsync(It.IsAny<String>(), It.IsAny<VerificationPurpose>(), It.IsAny<String>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((StartStatus.LimitExceeded, null));

            var result = await CreateHandler().Handle(new("user-1", "+380501234567"), CancellationToken.None);

            Assert.False(result.IsSuccess);
            Assert.Equal("DAILY_LIMIT_EXCEEDED", result.Error!.Code);
        }
    }
}
