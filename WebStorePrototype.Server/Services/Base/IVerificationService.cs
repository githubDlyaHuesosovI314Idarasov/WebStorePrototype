namespace WebStorePrototype.Server.Services.Base
{
    public enum VerificationPurpose { Email, Phone }
    public enum StartStatus { Sent, Cooldown, LimitExceeded }
    public enum ConfirmStatus { Ok, Invalid, TooManyAttempts }
    public interface IVerificationService
    {
        Task<(StartStatus Status, String? Code)> StartAsync(String userId, VerificationPurpose purpose, String target, CancellationToken ct);
        Task<(ConfirmStatus Status, String? Target)> ConfirmAsync(String userId, VerificationPurpose purpose, String code, CancellationToken ct);
    }
}
