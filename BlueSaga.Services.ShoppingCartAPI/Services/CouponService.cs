using System.Net.Http.Headers;
using System.Text.Json;
using BlueSaga.Services.ShoppingCartAPI.Models.Dto;
using BlueSaga.Services.ShoppingCartAPI.Services.IServices;

namespace BlueSaga.Services.ShoppingCartAPI.Services;

public class CouponService : ICouponService
{ 
    private readonly HttpClient _httpClient;

    public CouponService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("CouponAPI");
    }

    public async Task<CouponDto?> GetCouponAsync(string couponCode)
    {
        var response = await _httpClient.GetAsync($"/api/CouponAPI/{couponCode}");

        if (!response.IsSuccessStatusCode)
            return null;

        var apiResponse = await response.Content.ReadFromJsonAsync<ResponseDto>();
    
        if (apiResponse?.IsSuccess == true && apiResponse.Response != null)
        {
            var couponJson = JsonSerializer.Serialize(apiResponse.Response);
        
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        
            var coupon = JsonSerializer.Deserialize<CouponDto>(couponJson, options);
            return coupon;
        }

        return null;
    }
}