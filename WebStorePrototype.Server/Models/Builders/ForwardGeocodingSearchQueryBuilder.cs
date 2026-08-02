using System.Net.Mail;
using System.Runtime.CompilerServices;
using WebStorePrototype.Server.Models.API.Geocoding_API.Data;
using WebStorePrototype.Server.Models.API.Geocoding_API.QueryParams;

namespace WebStorePrototype.Server.Models.Builders
{
    public class ForwardGeocodingSearchQueryBuilder
    {
        private readonly ForwardGeocodingSearchQuery query = new ForwardGeocodingSearchQuery();
        public ForwardGeocodingSearchQueryBuilder Text(String Text)
        {
            query.Text = Text;
            return this;
        }
        public ForwardGeocodingSearchQueryBuilder Name(String Name)
        {
            query.Name = Name;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder HouseNumber(String HouseNumber)
        {
            query.HouseNumber = HouseNumber;
            return this;
        }
        public ForwardGeocodingSearchQueryBuilder Street(String Street)
        {
            query.Street = Street;
            return this;
        }
        public ForwardGeocodingSearchQueryBuilder PostCode( String PostCode)
        {
            query.PostCode = PostCode;
            return this;
        }
        public ForwardGeocodingSearchQueryBuilder City(String City)
        {
            query.City = City;
            return this;
        }
        public ForwardGeocodingSearchQueryBuilder State(String State)
        {
            query.State = State;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder Country(String Country)
        {
            query.Country = Country;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder Type(LocationType Type)
        {
            query.Type = Type;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder Language( String Language)
        {
            query.Language = Language;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder Filter(String Filter)
        {
            query.Filter = Filter;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder Bias( String Bias)
        {
            query.Bias = Bias;
            return this;
        }

        public ForwardGeocodingSearchQueryBuilder Format(String Format)
        {
            query.Format = Format;
            return this;
        }

        public ForwardGeocodingSearchQuery Build()
        {
            return query;
        }
    }
}
