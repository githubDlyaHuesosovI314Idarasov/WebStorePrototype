namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public record GeocodingResult(Double Lat, Double Lon, String Country, String CountryCode, String State, String StateCode, String City,
        String County, String CountyCode, String PostCode, String Street, String HouseNumber, String Suburb, String District, String Formatted,
        String AddressLine1, String AddressLine2, Datasource Datasource, String Category, ResultType ResultType, Rank Rank, String PlaceId, 
        BoundingBox BoundingBox, Timezone Timezone, String PlusCode, String PlusCodeShort, Decimal Distance, String Name);
}
