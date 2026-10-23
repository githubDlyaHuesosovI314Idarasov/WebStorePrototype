namespace WebStorePrototype.Server.Models.Response
{
    public record KcUserResponse(String Username, String? Email, String? FirstName, String? LastName, Dictionary<String, String[]> Attributes);
}
