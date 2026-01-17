namespace BlueSaga.Services.ShoppingCartAPI.Models.Dto;

public class CartDetailsDto
{
    public int CartDetailId { get; set; }
    public int ProductId { get; set; }
    public int Count { get; set; }
    
    public decimal Price { get; set; }
    public decimal TotalPrice => Price * Count;
    
    // For handling the situation where product get discarded after cart is created 
    public bool isActive { get; set; } = true;
    public string ProductName { get; set; } = "";
    public string image { get; set; } = "";
}
