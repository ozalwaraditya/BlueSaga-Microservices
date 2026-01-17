using AutoMapper;
using BlueSaga.Services.CouponAPI.Models;
using BlueSaga.Services.CouponAPI.Models.Dto;

namespace BlueSaga.Services.CouponAPI;

public class MappingConfig : Profile
{
    public MappingConfig()
    {
        CreateMap<Coupon, CouponDto>();
        CreateMap<CouponDto, Coupon>();
    }
}
