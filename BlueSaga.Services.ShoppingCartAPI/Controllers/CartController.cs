
using BlueSaga.Services.ShoppingCartAPI.Data;
using BlueSaga.Services.ShoppingCartAPI.Models;
using BlueSaga.Services.ShoppingCartAPI.Models.Dto;
using BlueSaga.Services.ShoppingCartAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.ShoppingCartAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ICouponService _couponService;
    private readonly ResponseDto _responseDto;
    private readonly AppDbContext _dbContext;

    public CartController(AppDbContext dbContext,  IProductService productService, ICouponService couponService)
    {
        _responseDto = new ResponseDto();
        _dbContext = dbContext;
        _productService = productService;
        _couponService = couponService;
    }

   [HttpGet("getcart/{userId}")]
    public async Task<ResponseDto> GetCart(string userId)
    {
        try
        {
            // Validation
            if (string.IsNullOrEmpty(userId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User ID is required";
                return _responseDto;
            }

            // Find user's cart with all items
            var cartHeader = await _dbContext.CartHeaders
                .Include(x => x.CartDetails)
                .FirstOrDefaultAsync(x => x.UserId == userId && x.Ordered == false);

            if (cartHeader == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Cart not found";
                return _responseDto;
            }

            // Map to DTO
            var cartDto = new CartDto
            {
                CartHeader = new CartHeaderDto
                {
                    CartHeaderId = cartHeader.CartHeaderId,
                    UserId = cartHeader.UserId,
                    CouponCode = cartHeader.CouponCode
                },
                CartDetails = new List<CartDetailsDto>()
            };

            // Fetch product details for each cart item
            foreach (var item in cartHeader.CartDetails)
            {
                var product = await _productService.GetProduct(item.ProductId);

                if (product != null)
                {
                    cartDto.CartDetails.Add(new CartDetailsDto
                    {
                        CartDetailId = item.CartDetailId,
                        ProductId = item.ProductId,
                        Count = item.Count,
                        Price = product.Price,
                        isActive = true,
                        ProductName = product.ProductName,
                        image = product.ProductImageUrl
                        // TotalPrice is calculated automatically by the property
                    });
                }
                else
                {
                    
                    cartDto.CartDetails.Add(new CartDetailsDto
                    {
                        CartDetailId = item.CartDetailId,
                        ProductId = item.ProductId,
                        isActive = false
                    });
                    
                }
            }

            // Calculate total amount
            cartDto.TotalAmount = cartDto.CartDetails.Sum(x => (int)x.TotalPrice);

            // Apply coupon discount if coupon exists
            if (!string.IsNullOrEmpty(cartHeader.CouponCode))
            {
                var coupon = await _couponService.GetCouponAsync(cartHeader.CouponCode);
                var couponDto = await _couponService.GetCouponAsync(cartHeader.CouponCode);

                if (coupon != null)
                {
                    // Check if cart meets minimum amount
                    if (cartDto.TotalAmount >= coupon.MinimumAmount)
                    {
                        cartDto.DiscountAmount = (int)coupon.DiscountAmount;
                    }
                }
            }
            
            // FinalAmount is calculated automatically by the property

            _responseDto.IsSuccess = true;
            _responseDto.Message = "Cart retrieved successfully";
            _responseDto.Response = cartDto;
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

    [HttpGet("ordered")]
    public async Task<ResponseDto> Ordered([FromQuery]string userId, [FromQuery] int cartHeaderId)
    {
        try
        {
            var cartHeader = await _dbContext.CartHeaders.FirstOrDefaultAsync(x =>
                x.UserId == userId && x.CartHeaderId == cartHeaderId
            );

            if (cartHeader == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Order not found";
                return _responseDto;
            }

            cartHeader.Ordered = true;
            await _dbContext.SaveChangesAsync();
            
            _responseDto.Message = "Order updated";
            _responseDto.Response = cartHeader;

        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        
        return _responseDto;
    }

   [HttpPost("add-item")]
    public async Task<ResponseDto> Add([FromBody]CartDto cartDto)
    {
        try
        {
            // Validation
            if (cartDto?.CartHeader == null || cartDto.CartDetails == null || !cartDto.CartDetails.Any())
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Invalid cart data";
                return _responseDto;
            }

            var userId = cartDto.CartHeader.UserId;
            
            // Check if user already has a cart
            var existingCartHeader = await _dbContext.CartHeaders
                .Include(x => x.CartDetails)
                .FirstOrDefaultAsync(x => x.UserId == userId && x.Ordered == false);

            if (existingCartHeader == null)
            {
                // Create new cart
                var cartHeader = new CartHeader
                {
                    UserId = userId
                };

                var cartDetail = new CartDetails
                {
                    ProductId = cartDto.CartDetails.First().ProductId,
                    Count = cartDto.CartDetails.First().Count,
                    CartHeader = cartHeader
                };

                _dbContext.CartHeaders.Add(cartHeader);
                _dbContext.CartDetails.Add(cartDetail);
                
                await _dbContext.SaveChangesAsync();
                
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Item added to cart successfully";
                _responseDto.Response = cartHeader;
            }
            else
            {
                // Update existing cart
                var incomingItem = cartDto.CartDetails.First();

                var existingCartDetail = existingCartHeader.CartDetails
                    .FirstOrDefault(x => x.ProductId == incomingItem.ProductId);

                if (existingCartDetail == null)
                {
                    // Add new item to cart
                    existingCartHeader.CartDetails.Add(new CartDetails
                    {
                        ProductId = incomingItem.ProductId,
                        Count = incomingItem.Count,
                        CartHeaderId = existingCartHeader.CartHeaderId
                    });
                }
                else
                {
                    // Update quantity
                    existingCartDetail.Count = incomingItem.Count;
                }

                await _dbContext.SaveChangesAsync();
                
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Cart updated successfully";
                _responseDto.Response = existingCartHeader;
            }
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }
    
    [HttpDelete("remove/{productId}")]
    public async Task<ResponseDto> RemoveFromCart(int productId, [FromQuery] string userId)
    {
        try
        {
            if (string.IsNullOrEmpty(userId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User ID is required";
                return _responseDto;
            }

            var cartHeader = await _dbContext.CartHeaders
                .Include(x => x.CartDetails)
                .FirstOrDefaultAsync(x => x.UserId == userId);

            if (cartHeader == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Cart not found";
                return _responseDto;
            }

            var cartDetail = cartHeader.CartDetails
                .FirstOrDefault(x => x.ProductId == productId);

            if (cartDetail == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Item not found in cart";
                return _responseDto;
            }

            _dbContext.CartDetails.Remove(cartDetail);

            if (cartHeader.CartDetails.Count == 1) 
            {
                _dbContext.CartHeaders.Remove(cartHeader);
                _responseDto.Message = "Item removed and cart deleted (was last item)";
            }
            else
            {
                _responseDto.Message = "Item removed from cart successfully";
            }

            await _dbContext.SaveChangesAsync();
        
            _responseDto.IsSuccess = true;
            _responseDto.Response = cartHeader.CartDetails.Count > 1 ? cartHeader : null;
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }
    
    
    [HttpPost("applycoupon")]
    public async Task<ResponseDto> ApplyCoupon([FromBody] ApplyCouponDto applyCouponDto)
    {
        try
        {
            // Validation
            if (string.IsNullOrEmpty(applyCouponDto.UserId))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "User ID is required";
                return _responseDto;
            }

            // Find user's cart
            var cartHeader = await _dbContext.CartHeaders
                .FirstOrDefaultAsync(x => x.UserId == applyCouponDto.UserId);

            if (cartHeader == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Cart not found";
                return _responseDto;
            }

            // If coupon code is empty, remove coupon from cart
            if (string.IsNullOrEmpty(applyCouponDto.CouponCode))
            {
                cartHeader.CouponCode = null;
                await _dbContext.SaveChangesAsync();
            
                _responseDto.IsSuccess = true;
                _responseDto.Message = "Coupon removed from cart";
                _responseDto.Response = cartHeader;
                return _responseDto;
            }

            // Validate coupon from coupon service
            var couponDto = await _couponService.GetCouponAsync(applyCouponDto.CouponCode);

            if (couponDto == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Invalid coupon code";
                return _responseDto;
            }

            // Apply coupon to cart
            cartHeader.CouponCode = applyCouponDto.CouponCode;
            await _dbContext.SaveChangesAsync();
        
            _responseDto.IsSuccess = true;
            _responseDto.Message = "Coupon applied successfully";
            _responseDto.Response = cartHeader;
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

}