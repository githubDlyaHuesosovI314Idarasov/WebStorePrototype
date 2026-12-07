using MediatR;
using Microsoft.Extensions.Options;
using WebStorePrototype.Server.Features.Keycloak.Queries;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Base;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record ConfirmPhoneChangeCommand(String UserId, String Code) : IRequest<Result>;

    public class ConfirmPhoneChangeHandler(IVerificationService verfication, IKeycloakPhoneAPI phoneNumberAPI, IOptions<KeycloakConfiguration> options,
        INotificationPublisher notifier, IMediator mediator, ILogger<ConfirmPhoneChangeHandler> logger)
        : IRequestHandler<ConfirmPhoneChangeCommand, Result>
    {
        public async Task<Result> Handle(ConfirmPhoneChangeCommand command, CancellationToken ct)
        {
            var (status, newPhone) = await verfication.ConfirmAsync(command.UserId, VerificationPurpose.Phone, command.Code, ct);
            if (status == ConfirmStatus.TooManyAttempts)
            {
                return Result.Failure(new Error("TOO_MANY_ATTEMPTS", "Too many attempts. Request a new code."));
            }
            if(status == ConfirmStatus.Invalid)
            {
                return Result.Failure(new Error("INVALID_CODE", ""));
            }

            var user = await mediator.Send(new GetUserQuery(command.UserId), ct);
            var oldPhone = user?.PhoneNumber ?? String.Empty;

            var response = await phoneNumberAPI.ChangePhoneNumberAsync(options.Value.Realm, new(command.UserId, oldPhone, newPhone), ct);
            var result = await SpiResult.FromTask(response, logger, "PHONE_CHANGE_FAILED");
            if (!result.IsSuccess)
            {
                return result;
            }

            if (!String.IsNullOrWhiteSpace(user?.Email))
            {
                await notifier.SendEmailAsync(new(command.UserId, "phone-changed", new()), ct);
            }
            if (!String.IsNullOrWhiteSpace(oldPhone))
            {
                await notifier.SendSmsAsync(new(oldPhone, "phone-changed", new()), ct);
            }
            return Result.Success();
        }
    }
}
