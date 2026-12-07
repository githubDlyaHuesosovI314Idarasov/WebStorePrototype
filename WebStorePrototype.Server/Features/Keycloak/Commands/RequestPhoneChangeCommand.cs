using MediatR;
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
        private static readonly PhoneNumberUtil Util = PhoneNumberUtil.GetInstance();

        public async Task<Result> Handle(RequestPhoneChangeCommand command, CancellationToken ct)
        {
            var e164 = Normalize(command.NewPhoneNumber);
            if (e164 is null)
            {
                return Result.Failure(new Error("INVALID_PHONE_NUMBER", "Invalid phone number."));
            }

            var (status, code) = await verification.StartAsync(command.UserId, VerificationPurpose.Phone, e164, ct);
            if (status == StartStatus.Cooldown)
            {
                return Result.Failure(new Error("TOO_MANY_REQUESTS", "Please wait before requesting a new code."));
            }
            if (status == StartStatus.LimitExceeded)
            {
                return Result.Failure(new Error("DAILY_LIMIT_EXCEEDED", "Daily limit reached. Try again tomorrow."));
            }

            await notifier.SendSmsAsync(new(e164, "phone-change-code", new() { ["code"] = code! }), ct);
            return Result.Success();
        }

        private String? Normalize(String raw)
        {
            if (String.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            var input = raw.Trim();
            if (!input.StartsWith('+'))
            {
                // E.164 only: numbers without a leading "+" are rejected.
                return null;
            }

            try
            {
                var number = Util.Parse(input, null);
                if (!Util.IsValidNumber(number))
                {
                    return null;
                }

                var region = Util.GetRegionCodeForNumber(number);
                if (region is null || !options.Value.AllowedRegions.Contains(region, StringComparer.OrdinalIgnoreCase))
                {
                    return null;
                }

                var type = Util.GetNumberType(number);
                if (type is not (PhoneNumberType.MOBILE or PhoneNumberType.FIXED_LINE_OR_MOBILE))
                {
                    return null;
                }

                return Util.Format(number, PhoneNumberFormat.E164);
            }
            catch (NumberParseException)
            {
                return null;
            }
        }
    }
}
