using System.Text.Json;
using BlueSaga.Services.OrderAPI.Data;
using BlueSaga.Services.OrderAPI.Enums;
using BlueSaga.Services.OrderAPI.Models;
using BlueSaga.Services.OrderAPI.Models.Dto;
using BlueSaga.Services.OrderAPI.Service;
using BlueSaga.Services.OrderAPI.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.OrderAPI.Controller;

[ApiController]
[Route("api/order")]
public class OrderController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private HttpClient _httpClient;
    private ResponseDto _responseDto;
    private readonly IRabbitMQEventPublisher _eventPublisher;

    public OrderController(AppDbContext dbContext, IHttpClientFactory httpClientFactory,
        IRabbitMQEventPublisher eventPublisher)
    {
        _httpClient = httpClientFactory.CreateClient("CartAPI");
        _dbContext = dbContext;
        _responseDto = new ResponseDto();
        _eventPublisher = eventPublisher;
    }

    [HttpGet]
    [Route("my-order")]
    public async Task<ResponseDto> Get( [FromQuery] string userId, [FromQuery] int currentPage = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = _dbContext.Orders
                .AsNoTracking()
                .Where(o => o.UserId.ToLower() == userId.ToLower());

            var totalItems = await query.CountAsync();

            var orders = await query
                .OrderByDescending(o => o.CreatedAt) 
                .Skip((currentPage - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            _responseDto.Response = new
            {
                Items = orders,
                TotalItems = totalItems,
                // CurrentPage = currentPage,
                // PageSize = pageSize,
                // TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
            };

            _responseDto.Message = orders.Any() ? "Orders found" : "No orders found";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }


    [HttpPost]
    [Route("checkout")]
    public async Task<ResponseDto> Checkout(OrdersDto orders)
    {
        try
        {
            var dbOrder = await _dbContext.Orders
                .FirstOrDefaultAsync(x => x.CartHeaderId == orders.CartHeaderId &&
                                          x.UserId.ToLower().Equals(orders.UserId.ToLower()) );

            if (dbOrder != null)
            {
                dbOrder.FullName = (string.IsNullOrEmpty(orders.FullName)) ? dbOrder.FullName : orders.FullName;
                dbOrder.PhoneNumber = (orders.PhoneNumber == 0) ? dbOrder.PhoneNumber : orders.PhoneNumber;
                dbOrder.Address = (string.IsNullOrEmpty(orders.Address)) ? dbOrder.Address : orders.Address;
                dbOrder.TotalAmount = orders.TotalAmount;
                dbOrder.OrderStatus = OrderStatus.Pending;
                dbOrder.PaymentStatus = PaymentStatus.Pending;

                await _dbContext.SaveChangesAsync();

                _responseDto.Message = "Order updated";
                
                var eventPayLoad = new EventPayload()
                {
                    UserId = dbOrder.UserId,
                    EventType = SD.OrderUpdate,
                    Data = JsonSerializer.Serialize(dbOrder)
                };
                
                _eventPublisher.PublishEvent(eventPayLoad);
                
                _responseDto.Response = dbOrder;
            }
            else
            {
                var newOrder = new Orders
                {
                    UserId = orders.UserId,
                    CartHeaderId = orders.CartHeaderId,
                    FullName = orders.FullName,
                    PhoneNumber = orders.PhoneNumber,
                    Address = orders.Address,
                    TotalAmount = orders.TotalAmount,
                    OrderStatus = OrderStatus.Pending,
                    PaymentStatus = PaymentStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                await _dbContext.Orders.AddAsync(newOrder);
                await _dbContext.SaveChangesAsync();

                var eventPayLoad = new EventPayload()
                {
                    UserId = newOrder.UserId,
                    EventType = SD.OrderPlaced,
                    Data = JsonSerializer.Serialize(newOrder)
                };
                
                _eventPublisher.PublishEvent(eventPayLoad);

                _responseDto.Message = "Order created";
                _responseDto.Response = newOrder;
            }

            
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

    [HttpPost]
    [Route("place-order")]
    public async Task<ResponseDto> PlaceOrder([FromQuery] int orderId)  
    {
        try
        {
            var order = await _dbContext.Orders
                .FirstOrDefaultAsync(o => o.OrderId == orderId);

            if (order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Order not found";
                return _responseDto;
            }

            order.OrderStatus = OrderStatus.Placed;
            order.PaymentStatus = PaymentStatus.Processed;

            await _dbContext.SaveChangesAsync();

            var response = await _httpClient.GetAsync(
                $"/api/Cart/ordered?userId={order.UserId}&cartHeaderId={order.CartHeaderId}"
            );

            if (!response.IsSuccessStatusCode)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Order API call failed"
                };
            }

            var eventPayLoad = new EventPayload()
            {
                UserId = order.UserId,
                EventType = SD.OrderPlaced + " " + SD.PaymentProceeded,
                Data = JsonSerializer.Serialize(order)
            };
                
            _eventPublisher.PublishEvent(eventPayLoad);
            
            _responseDto.IsSuccess = true;
            _responseDto.Message = "Order placed";
            _responseDto.Response = order;
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;  
    }
    
    [HttpPost]
    [Route("fail-order")]
    public async Task<ResponseDto> Failed([FromQuery] int orderId)  
    {
        try
        {
            var order = await _dbContext.Orders.FindAsync(orderId);

            if (order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Order not found";
                return _responseDto;
            }
            
            var userId = order.UserId;
            order.PaymentStatus = PaymentStatus.Failed;

            await _dbContext.SaveChangesAsync();

            var eventPayLoad = new EventPayload()
            {
                UserId = userId,
                EventType = SD.PaymentFail,
                Data = JsonSerializer.Serialize(order)
            };
                
            _eventPublisher.PublishEvent(eventPayLoad);
            _responseDto.IsSuccess = true;
            _responseDto.Message = "Order marked as failed";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }
    
    [HttpDelete]
    [Route("discard-order")]
    public async Task<ResponseDto> DiscardOrder(int orderId)
    {
        try
        {
            var order = await _dbContext.Orders.FindAsync(orderId);

            if (order == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Order not found";
                return _responseDto;
            }

            order.OrderStatus = OrderStatus.Cancelled;
            await _dbContext.SaveChangesAsync();
            

            var eventPayLoad = new EventPayload()
            {
                UserId = order.UserId,
                EventType = SD.OrderDiscard,
                Data = JsonSerializer.Serialize(order)
            };
                
            _eventPublisher.PublishEvent(eventPayLoad);
            _responseDto.IsSuccess = true;
            _responseDto.Message = "Order deleted successfully";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }
}