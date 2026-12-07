using MassTransit.Configuration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using PhoneNumbers;
using WebStorePrototype.Server.Models.API.Common;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services.Base;
using INotificationPublisher = WebStorePrototype.Server.Services.Base.Publishers.INotificationPublisher;

namespace WebStorePrototype.Server.Features.Keycloak.Commands
{
    public record RequestPhoneChangeCommand(String UserId, String NewPhoneNumber) : IRequest<Result>;

    public class RequestPhoneChangeHandler(IVerificationService verification, INotificationPublisher notifier, IOptions<PhoneOptions> options)
        : IRequestHandler<RequestPhoneChangeCommand, Result>
    {
        private readonly PhoneNumberUtil Util = PhoneNumberUtil.GetInstance();
        public async Task<Result> Handle(RequestPhoneChangeCommand command, CancellationToken ct)
        {
            var e164 = Normalize(command.NewPhoneNumber);
            if(e164 == null)
            {
                return Result.Failure(new Error("INVALID_PHONE_NUMBER", "Invalid phone number."));
            }

            var (status, code) = await verification.StartAsync(command.UserId,VerificationPurpose.Phone, e164, ct);
            if(status == StartStatus.Cooldown)
            {
                return Result.Failure(new Error("TOO_MANY_REQUESTS", "Please wait before requesting a new code."));
            }
            if(status == StartStatus.LimitExceeded)
            {
                return Result.Failure(new Error("DAILY_LIMIT_EXCEEDED", "Daily limit reached. Try again tomorrow."));
            }

            await notifier.SendSmsAsync(new(e164, "phone-change-code", new() { ["code"] = code! } ), ct);
            return Result.Success();
        }
        
        private String? Normalize(String raw)
        {
            try
            {
                var n = Util.Parse(raw.Trim(), null);
                if (!Util.IsValidNumber(n))
                {
                    return null;
                }
                if (!options.Value.AllowedCountries.Contains(Util.GetRegionCodeForNumber(n)))
                {
                    return null;
                }
                var type = Util.GetNumberType(n);
                if(type is not (PhoneNumberType.MOBILE or PhoneNumberType.FIXED_LINE_OR_MOBILE))
                {
                    return Util.Format(n, PhoneNumberFormat.E164);
                }
            }
            catch (NumberParseException ex)
            {
                return null;
            }
            return null;
        }
    
    }


}
