using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace BlueSaga.Services.ShoppingCartAPI.Models;

[Table("cart_details", Schema = "bs_app")]
public class CartDetails
{
    [Key]
    [Column("cart_detail_id")]
    public int CartDetailId { get; set; }

    [Required]
    [Column("cart_header_id")]
    public int CartHeaderId { get; set; }

    [ForeignKey(nameof(CartHeaderId))]
    [JsonIgnore]  // ← Add this

    public CartHeader CartHeader { get; set; } = null!;

    [Column("product_id")]
    public int ProductId { get; set; }
    
    [Range(1, int.MaxValue)]
    [Column("count")]
    public int Count { get; set; }
}
