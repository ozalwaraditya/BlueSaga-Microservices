using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSaga.Services.ProductAPI.Model;

[Table("product", Schema = "bs_app")]
public class Product
{
    [Key]
    [Column("product_id")]
    public int ProductId { get; set; }

    [Required]
    [Column("product_name")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    // FK → Category
    [Required]
    [Column("category_id")]
    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    [Required]
    [Column("product_image_url")]
    public string ProductImageUrl { get; set; } = string.Empty;

    [Required]
    [Column("price")]
    public int Price { get; set; }

    // Navigation → Inventory (1-to-1)
    public Inventory Inventory { get; set; } = null!;
}