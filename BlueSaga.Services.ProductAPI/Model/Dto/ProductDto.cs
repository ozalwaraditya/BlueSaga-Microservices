namespace BlueSaga.Services.ProductAPI.Model.Dto;

public class ProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string ProductImageUrl { get; set; } = string.Empty;
    public int Price { get; set; }

    // Flattened inventory fields
    public int StockQuantity { get; set; }
    public int ReservedQuantity { get; set; }
}
