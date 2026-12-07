namespace WebStorePrototype.Server.Models.Keycloak
{
    public record AccountOperationResult(Boolean IsSuccess, Int32 StatusCode, String? ErrorCode = null, String? Message = null);
}
