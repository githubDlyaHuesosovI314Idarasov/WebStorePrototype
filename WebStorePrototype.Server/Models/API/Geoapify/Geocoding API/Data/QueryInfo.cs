namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public record QueryInfo(String Text, String HouseNumber, String Street, String Postcode, String City, String State, String Country, ParsedQueryComponents Parsed);
}
