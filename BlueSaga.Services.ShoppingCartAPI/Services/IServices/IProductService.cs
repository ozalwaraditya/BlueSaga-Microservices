using BlueSaga.Services.ShoppingCartAPI.Models.Dto;

namespace BlueSaga.Services.ShoppingCartAPI.Services.IServices;

public interface IProductService
{
    public Task<ProductDto?> GetProduct(int productId);
    
}