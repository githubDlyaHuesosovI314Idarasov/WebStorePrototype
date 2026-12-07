using MediatR;
using WebStorePrototype.Server.Features.Keycloak.Queries;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.Base;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record ConfirmEmailChangeCommand(String UserId, String Code) : IRequest<Result>;

    public class ConfirmEmailChangeHandler(IVerificationService verification,
        IKeycloakEmailService emailService, INotificationPublisher notifier,
        IMediator mediator, ILogger<ConfirmEmailChangeHandler> logger)
        : IRequestHandler<ConfirmEmailChangeCommand, Result>
    {
        public async Task<Result> Handle(ConfirmEmailChangeCommand command, CancellationToken ct)
        {

            var (status, newEmail) = await verification.ConfirmAsync(command.UserId, VerificationPurpose.Email, command.Code, ct);
            if(status == ConfirmStatus.TooManyAttempts)
            {
                return Result.Failure(new Error("TOO_MANY_ATTEMPTS", "Too many attempts. Request a new code."));
            }
            if(status != ConfirmStatus.Ok)
            {
                return Result.Failure(new Error("INVALID_CODE", "Invalid or expired code."));
            }

            var user = await mediator.Send(new GetUserQuery(command.UserId), ct);
            var oldEmail = user?.Email ?? String.Empty;

            var response = await emailService.ChangeEmailAsync(new ChangeEmailSpiRequest(command.UserId, oldEmail, newEmail!), ct);
            var result = await SpiResult.FromTask(response, logger, "EMAIL_CHANGE_FAILED");
            if (!result.IsSuccess)
            {
                return result;
            }

            if (!String.IsNullOrEmpty(oldEmail))
            {
                await notifier.SendEmailAsync(new(oldEmail, "email-changed", new()), ct);
            }
            return Result.Success();
        }
    }
}
