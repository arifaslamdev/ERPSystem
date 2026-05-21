using AutoMapper;
using ERP.Domain.ValueObjects;
using ERP.Application.DTOs.HR;

namespace ERP.Application.Mappings;
public class MappingProfile : Profile
{
public MappingProfile()
    {
        ConfigureValueObjectMappings();
    }
private void ConfigureValueObjectMappings()
    {
        // Money -> decimal (extracts the Amount property)
        CreateMap<Money, decimal>()
            .ConvertUsing(src => src.Amount);

        // Address -> AddressDto
        CreateMap<Address, AddressDto>()
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.State, opt => opt.MapFrom(src => src.State))
            .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country))
            .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.ZipCode));

        // AddressDto -> Address
        CreateMap<AddressDto, Address>()
            .ConvertUsing(src => new Address(src.Street, src.City, src.State, src.Country, src.ZipCode));

        // Period -> string (formats as "yyyy-MM-dd to yyyy-MM-dd")
        CreateMap<Period, string>()
            .ConvertUsing(src => src.ToString());
    }
}
