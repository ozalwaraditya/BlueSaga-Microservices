using AutoMapper;
using BlueSaga.Services.ShoppingCartAPI.Models;
using BlueSaga.Services.ShoppingCartAPI.Models.Dto;

namespace BlueSaga.Services.ShoppingCartAPI;

public class MappingConfig
{
    public static MapperConfiguration RegisterMaps()
    {
        var mappingConfig = new MapperConfiguration(config =>
        {
            config.CreateMap<CartHeader, CartHeaderDto>()
                .ReverseMap();

            // CartDetails → CartDetailsDto
            config.CreateMap<CartDetails, CartDetailsDto>()
                .ForMember(dest => dest.Price,
                    opt => opt.Ignore())              // Comes from Product / Inventory service
                .ForMember(dest => dest.isActive,
                    opt => opt.Ignore())              // Derived business logic
                .ForMember(dest => dest.TotalPrice,
                    opt => opt.Ignore());             // Computed property

            // CartDetailsDto → CartDetails
            config.CreateMap<CartDetailsDto, CartDetails>()
                .ForMember(dest => dest.CartHeader,
                    opt => opt.Ignore())              // Navigation property
                .ForMember(dest => dest.CartHeaderId,
                    opt => opt.Ignore());              // Usually set explicitly


            // Optional: CartHeader → CartDto (manual composition usually preferred)
            config.CreateMap<CartHeader, CartDto>()
                .ForMember(dest => dest.CartHeader,
                    opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.CartDetails,
                    opt => opt.MapFrom(src => src.CartDetails))
                .ForMember(dest => dest.TotalAmount,
                    opt => opt.Ignore())
                .ForMember(dest => dest.DiscountAmount,
                    opt => opt.Ignore());

        });

        return mappingConfig;
    }
}
