namespace BlueSaga.Services.ShoppingCartAPI.Models.Dto;

public class CartHeaderDto
{
    public int CartHeaderId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? CouponCode { get; set; }
    public bool Ordered { get; set; } = false;
}
