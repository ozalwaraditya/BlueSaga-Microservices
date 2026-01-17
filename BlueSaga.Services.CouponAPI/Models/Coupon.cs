using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlueSaga.Services.CouponAPI.Models;

[Table("coupons", Schema = "bs_app")]
public class Coupon
{
    [Key]
    [Column("coupon_id")]
    public int CouponId { get; set; }

    [Required]
    [Column("coupon_name")]
    [MaxLength(100)]
    public string CouponName { get; set; } = string.Empty;

    [Required]
    [Column("minimum_amount")]
    public double MinimumAmount { get; set; }

    [Column("discount_amount")]
    public double DiscountAmount { get; set; }
}