using AutoMapper;
using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Model.Dto;

namespace BlueSaga.Services.ProductAPI;

public class MappingConfig
{
    public static MapperConfiguration RegisterMaps()
    {
        var mappingConfig = new MapperConfiguration(config =>
        {
            // Category
            config.CreateMap<Category, CategoryDto>().ReverseMap();

            // Inventory
            config.CreateMap<Inventory, InventoryDto>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.ProductName))
                .ReverseMap()
                .ForMember(dest => dest.Product,
                    opt => opt.Ignore());


            // Product → ProductDto (Flatten Category + Inventory)
            config.CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.StockQuantity,
                    opt => opt.MapFrom(src => src.Inventory.StockQuantity))
                .ForMember(dest => dest.ReservedQuantity,
                    opt => opt.MapFrom(src => src.Inventory.ReservedQuantity));

            // ProductDto → Product (Ignore navigations)
            config.CreateMap<ProductDto, Product>()
                .ForMember(dest => dest.Category, opt => opt.Ignore())
                .ForMember(dest => dest.Inventory, opt => opt.Ignore());
        });

        return mappingConfig;
    }
}
