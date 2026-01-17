namespace BlueSaga.Services.ShoppingCartAPI.Models.Dto;

public class CartDto
{
    public CartHeaderDto CartHeader { get; set; } = new();
    public List<CartDetailsDto> CartDetails { get; set; } = new();

    public int TotalAmount { get; set; }
    public int DiscountAmount { get; set; }

    public int FinalAmount => TotalAmount - DiscountAmount;
}
