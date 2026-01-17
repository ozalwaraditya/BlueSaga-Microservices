using BlueSaga.Services.ShoppingCartAPI.Models.Dto;

namespace BlueSaga.Services.ShoppingCartAPI.Services.IServices;

public interface ICouponService
{
    public Task<CouponDto?> GetCouponAsync(string couponCode);
}