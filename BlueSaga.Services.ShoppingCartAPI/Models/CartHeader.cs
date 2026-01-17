using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSaga.Services.ShoppingCartAPI.Models;

[Table("cart_header", Schema = "bs_app")]
public class CartHeader
{
    [Key]
    [Column("cart_header_id")]
    public int CartHeaderId { get; set; }

    [Required]
    [Column("user_id")]
    public string UserId { get; set; } = null!;

    [Column("coupon_code")]
    public string? CouponCode { get; set; }
    
    [Column("Ordered")]
    public bool Ordered { get; set; } = false;

    public ICollection<CartDetails> CartDetails { get; set; } = new List<CartDetails>();
}
