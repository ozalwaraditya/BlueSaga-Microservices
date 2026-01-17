using BlueSaga.Services.AuthAPI.Models;
using BlueSaga.Services.AuthAPI.Models.Dto;

namespace BlueSaga.Services.AuthAPI.Services.IServices;

public interface IJwtTokenGenerator
{
    public Task<string> GenerateToken(ApplicationUser applicationUser);
}