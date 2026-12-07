using MediatR;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record ChangeEmailCommand(String UserId, ChangeEmailRequest Request) : IRequest<Result>;

    public class ChangeEmailCommandHandler : IRequestHandler<ChangeEmailCommand, Result>
    {
        private readonly IKeycloakEmailService _service;
        private readonly ILogger<ChangeEmailCommandHandler> _logger;
        public ChangeEmailCommandHandler(IKeycloakEmailService service, ILogger<ChangeEmailCommandHandler> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<Result> Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
        {
            var changeEmailRequest = ChangeEmailRequestFactory.Create(request.UserId, request.Request.CurrentEmail, request.Request.NewEmail);
            var response = await _service.ChangeEmailAsync(changeEmailRequest, cancellationToken);

            if (response.IsSuccessful)
            {
                _logger.LogInformation("Email changed successfully.");
                return Result.Success();
            }

            _logger.LogError(
                $"Failed to change email. StatusCode: {response.StatusCode}, " +
                $"ErrorCode: {response.Content?.Code}, ErrorMessage: {response.Content?.Message}, " +
                $"HasContent: {response.Content is not null}, RefitError: {response.Error?.GetType().Name}"
            );
            var code = response.Content?.Code ?? "EMAIL_CHANGE_FAILED";
            var message = response.Content?.Message ?? "Unable to change email.";

            return Result.Failure(new Error(code, message));
        }
    }
}
