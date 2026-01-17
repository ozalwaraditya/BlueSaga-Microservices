using AutoMapper;
using BlueSaga.Services.CouponAPI.Data;
using BlueSaga.Services.CouponAPI.Models;
using BlueSaga.Services.CouponAPI.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.CouponAPI.Controller;

[ApiController]
[Route("api/[controller]")]
public class CouponAPIController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public CouponAPIController(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ResponseDto> Get([FromQuery]int currentPage,[FromQuery] int pageSize)
    {
        var response = new ResponseDto();

        try
        {
            var coupons = 
                        await _dbContext.Coupons.GroupBy(_ => 1)
                            .Select(c => new
                            {
                                TotalCoupons = c.Count(),
                                Items = c.OrderBy(x => x.CouponId).Skip((currentPage - 1) * pageSize).Take(pageSize).ToList()
                            }).FirstOrDefaultAsync();

            if (coupons == null)
            {
                response.Response = new
                {
                    Items = _mapper.Map<IEnumerable<CouponDto>>(new List<Coupon>()),
                    totalItems = 0,
                };
            }
            else
            {
                response.Response = new
                {
                    Items = _mapper.Map<IEnumerable<CouponDto>>(coupons.Items),
                    totalItems = coupons.TotalCoupons,
                };
            }
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }

        return response;
    }

    [HttpGet]
    [Route("{couponCode}")]
    public async Task<ResponseDto> Get(string couponCode)
    {
        var response = new ResponseDto();

        try
        {
            var coupon = await _dbContext.Coupons
                .FirstOrDefaultAsync(c => c.CouponName.ToLower().Equals(couponCode.ToLower()));

            if (coupon == null)
            {
                response.IsSuccess = false;
                response.Message = "Coupon not found";
            }
            else
            {
                response.Response = _mapper.Map<CouponDto>(coupon);
            }
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }

        return response;
    }
    
    [HttpGet("{id:int}")]
    public async Task<ResponseDto> Get(int id)
    {
        var response = new ResponseDto();

        try
        {
            var coupon = await _dbContext.Coupons
                .FirstOrDefaultAsync(c => c.CouponId == id);

            if (coupon == null)
            {
                response.IsSuccess = false;
                response.Message = "Coupon not found";
            }
            else
            {
                response.Response = _mapper.Map<CouponDto>(coupon);
            }
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }

        return response;
    }

    [HttpPost]
    public async Task<ResponseDto> Post([FromBody] CouponDto couponDto)
    {
        var response = new ResponseDto();

        try
        {
            var coupon = _mapper.Map<Coupon>(couponDto);
            
            _dbContext.Coupons.Add(coupon);
            await _dbContext.SaveChangesAsync();

            response.Response = _mapper.Map<CouponDto>(coupon);
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }

        return response;
    }

    [HttpPut("{id:int}")]
    public async Task<ResponseDto> Put(int id, [FromBody] CouponDto couponDto)
    {
        var response = new ResponseDto();

        try
        {
            var coupon = await _dbContext.Coupons.FindAsync(id);

            if (coupon == null)
            {
                response.IsSuccess = false;
                response.Message = "Coupon not found";
                return response;
            }

            _mapper.Map(couponDto, coupon); // Update entity
            await _dbContext.SaveChangesAsync();

            response.Response = _mapper.Map<CouponDto>(coupon);
        }
        catch (Exception ex)
        {
            var innerException = ex;
            while (innerException.InnerException != null)
            {
                innerException = innerException.InnerException;
            }
        
            response.Message = innerException.Message;
        }

        return response;
    }

    [HttpDelete("{id:int}")]
    public async Task<ResponseDto> Delete(int id)
    {
        var response = new ResponseDto();

        try
        {
            var coupon = await _dbContext.Coupons.FindAsync(id);

            if (coupon == null)
            {
                response.IsSuccess = false;
                response.Message = "Coupon not found";
                return response;
            }

            _dbContext.Coupons.Remove(coupon);
            await _dbContext.SaveChangesAsync();

            response.Response = true;
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = ex.Message;
        }

        return response;
    }
}
