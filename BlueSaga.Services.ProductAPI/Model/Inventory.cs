using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSaga.Services.ProductAPI.Model;

[Table("inventory", Schema = "bs_app")]
public class Inventory
{
    [Key]
    [Column("inventory_id")]
    public int InventoryId { get; set; }

    [Required]
    [Column("product_id")]
    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Column("stock_quantity")]
    public int StockQuantity { get; set; }

    [Column("reserved_quantity")]
    public int ReservedQuantity { get; set; }

    [Column("created_on")]
    public DateTime CreatedOn { get; set; }

    [Column("latest_update")]
    public DateTime LatestUpdated { get; set; }
}