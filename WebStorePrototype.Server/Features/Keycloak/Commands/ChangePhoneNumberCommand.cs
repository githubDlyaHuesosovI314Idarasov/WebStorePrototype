using MediatR;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record ChangePhoneNumberCommand(String UserId, ChangePhoneNumberRequest Request) : IRequest<Result>;
    public class ChangePhoneNumberCommandHandler : IRequestHandler<ChangePhoneNumberCommand, Result>
    {
        private IKeycloakPhoneService _service;
        private ILogger<ChangePhoneNumberCommandHandler> _logger;

        public ChangePhoneNumberCommandHandler(IKeycloakPhoneService service, ILogger<ChangePhoneNumberCommandHandler> logger)
        {
            _service = service;
            _logger = logger;
        }
        public async Task<Result> Handle(ChangePhoneNumberCommand request, CancellationToken cancellationToken)
        {
            var changePhoneNumberRequest = ChangePhoneNumberRequestFactory.Create(request.UserId, request.Request.CurrentPhoneNumber, request.Request.NewPhoneNumber);
            var response = await _service.ChangePhoneNumberAsync(changePhoneNumberRequest, cancellationToken);

            if (response.IsSuccessful)
            {
                _logger.LogInformation("Phone number changed successfully.");
                return Result.Success();
            }
            _logger.LogError(
                $"Failed to change phone number. StatusCode: {response.StatusCode}, " +
                $"ErrorCode: {response.Content?.Code}, ErrorMessage: {response.Content?.Message}, " +
                $"HasContent: {response.Content is not null}, RefitError: {response.Error?.GetType().Name}");

            var code = response.Content?.Code ?? "PHONE_NUMBER_CHANGE_FAILED";
            var message = response.Content?.Message ?? "Unable to change phone number.";

            return Result.Failure(new Error(code, message));
        }
    }
}
