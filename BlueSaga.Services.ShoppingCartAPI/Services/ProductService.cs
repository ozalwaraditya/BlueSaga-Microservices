using System.Text.Json;
using BlueSaga.Services.ShoppingCartAPI.Models.Dto;
using BlueSaga.Services.ShoppingCartAPI.Services.IServices;

namespace BlueSaga.Services.ShoppingCartAPI.Services;

public class ProductService : IProductService
{
    // /api/Product/GetProductById/{productId}
    private readonly HttpClient _httpClient;

    public ProductService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("ProductAPI");
    }

    public async Task<ProductDto?> GetProduct(int productId)
    {
        var url = $"/api/Product/{productId}";
        var response = await _httpClient.GetAsync(url);

        if (!response.IsSuccessStatusCode)
            return null;

        // Deserialize to ResponseDto first, then extract the product
        var apiResponse = await response.Content.ReadFromJsonAsync<ResponseDto>();
    
        if (apiResponse?.IsSuccess == true && apiResponse.Response != null)
        {
            // Convert the Response object to ProductDto
            var productJson = JsonSerializer.Serialize(apiResponse.Response);
            var product = JsonSerializer.Deserialize<ProductDto>(productJson);
            return product;
        }

        return null;
    }
}