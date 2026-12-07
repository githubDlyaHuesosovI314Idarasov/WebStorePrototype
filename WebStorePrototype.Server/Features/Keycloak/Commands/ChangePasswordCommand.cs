using MassTransit.Configuration;
using MediatR;
using Microsoft.Extensions.Options;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Base;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;
using WebStorePrototype.Server.Services.Base.Publishers;
using WebStorePrototype.Server.Features.Keycloak.Queries;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record ChangePasswordCommand(String UserId, String SessionId, String NewPassword) : IRequest<Result>;

    public class ChangePasswordHandler(IKeycloakPasswordAPI api, INotificationPublisher notifier, IOptions<KeycloakConfiguration> options, ILogger<ChangePasswordHandler> logger, IMediator mediator) : IRequestHandler<ChangePasswordCommand, Result>
    {
        public async Task<Result> Handle(ChangePasswordCommand command, CancellationToken ct)
        {
            var response = await api.ChangePasswordAsync(options.Value.Realm, new ChangePasswordSpiRequest(command.UserId, command.NewPassword, command.SessionId), ct);
            var result = await SpiResult.FromTask(response, logger, "PASSWORD_CHANGE_FAILED");

            if (!result.IsSuccess)
            {
                return result;
            }
            var user = await mediator.Send(new GetUserQuery(command.UserId));
            if (!String.IsNullOrWhiteSpace(user?.Email))
            {
                await notifier.SendEmailAsync(new(user.Email, "password-changed", new()), ct);
            }

            return Result.Success();

        }


    }
}

