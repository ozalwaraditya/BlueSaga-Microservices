namespace BlueSaga.Services.ShoppingCartAPI.Models.Dto;

public class CouponDto
{
    public int CouponId { get; set; }
    public string CouponName { get; set; } = string.Empty;
    public double MinimumAmount { get; set; }
    public double DiscountAmount { get; set; }
}
