using AutoMapper;
using DAL.Models;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data;

namespace WebStorePrototype.Server.Models.Mapping
{
    public class AutocompleteResultProfile : Profile
    {
        public AutocompleteResultProfile() {

            CreateMap<AutocompleteResult, CityInfo>()
                .ForMember(
                    dest => dest.Name,
                    opt => opt.MapFrom(src => src.City)
                )
                .ForMember(
                    dest => dest.State,
                    opt => opt.MapFrom(src => src.State)
                )
                .ForMember(
                    dest => dest.PostalCode,
                    opt => opt.MapFrom(src => src.PostCode)
                )
                .ForMember(
                    dest => dest.Country,
                    opt => opt.MapFrom(src => src.Country)
                )
                .ForMember(
                    dest => dest.District,
                    opt => opt.MapFrom(src => src.District)
                )
                .ForMember(
                    dest => dest.PlaceId,
                    opt => opt.MapFrom(src => src.PlaceId)
                );

            CreateMap<AutocompleteResult, StreetInfo>()
                .ForMember(
                    dest => dest.Name,
                    opt => opt.MapFrom(src => src.Name)
                )
                .ForMember(
                    dest => dest.State,
                    opt => opt.MapFrom(src => src.State)
                )
                .ForMember(
                    dest => dest.Suburb,
                    opt => opt.MapFrom(src => src.Suburb)
                )
                .ForMember(
                    dest => dest.City,
                    opt => opt.MapFrom(src => src.City)
                )
                .ForMember(
                    dest => dest.PostalCode,
                    opt => opt.MapFrom(src => src.PostCode)
                );
            
        }

    }
}
