using System;
using BlueSaga.Services.OrderAPI.Enums;

public class OrdersDto
{
    public int OrderId { get; set; }

    public int CartHeaderId { get; set; }

    public string UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public long PhoneNumber { get; set; }

    public string Address { get; set; } = string.Empty;

    public int TotalAmount { get; set; }

    public OrderStatus OrderStatus { get; set; }

    public PaymentStatus PaymentStatus { get; set; }

}