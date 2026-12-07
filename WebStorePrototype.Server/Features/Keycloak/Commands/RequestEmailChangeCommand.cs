using MediatR;
using System.ComponentModel.DataAnnotations;
using WebStorePrototype.Server.Features.Keycloak.Queries;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Services.Base;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record RequestEmailChangeCommand(String UserId, String NewEmail) : IRequest<Result>;

    public class RequestEmailChangeHandler(IVerificationService verification, INotificationPublisher notifier, IMediator mediator)
        : IRequestHandler<RequestEmailChangeCommand, Result>
    {
        public async Task<Result> Handle(RequestEmailChangeCommand command, CancellationToken ct)
        {
            var newEmail = command.NewEmail.Trim().ToLowerInvariant();
            if (newEmail.Length > 254 || !new EmailAddressAttribute().IsValid(newEmail)) 
            {
                return Result.Failure(new Error("INVALID_EMAIL", "Invalid email address"));
            }

            var (status, code) = await verification.StartAsync(command.UserId, VerificationPurpose.Email, newEmail, ct);
            if(status == StartStatus.Cooldown)
            {
                return Result.Failure(new Error("TOO_MANY_REQUESTS", "Please wait before requesting a new code."));
            }
            if (status == StartStatus.LimitExceeded)
            {
                return Result.Failure(new Error("DAILY_LIMIT_EXCEEDED", "Daily limit reached. Try again tomorrow."));
            }

            await notifier.SendEmailAsync(new(newEmail, "email-change-code", new() { ["code"] = code! }), ct);

            var user = await mediator.Send(new GetUserQuery(command.UserId), ct);
            if (!String.IsNullOrWhiteSpace(user?.Email))
            {
                await notifier.SendEmailAsync(new(user.Email, "email-change-requested", new()), ct);
            }
            return Result.Success();
        }
    }
}

