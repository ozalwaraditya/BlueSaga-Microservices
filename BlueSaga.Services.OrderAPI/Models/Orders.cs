using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BlueSaga.Services.OrderAPI.Enums;

namespace BlueSaga.Services.OrderAPI.Models;


[Table("orders", Schema = "bs_app")]
public class Orders
{
    [Key]
    [Column("order_id")]
    public int OrderId { get; set; }

    [Column("cart_header_id")]
    public int CartHeaderId { get; set; }

    [Column("user_id")]
    public string UserId { get; set; }

    [MaxLength(100)]
    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Column("phone_number")]
    public long PhoneNumber { get; set; }

    [MaxLength(200)]
    [Column("address")]
    public string Address { get; set; } = string.Empty;

    [Column("total_amount")]
    public int TotalAmount { get; set; }

    [Column("order_status")] 
    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

    [Column("payment_status")]
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}