using BlueSaga.Services.AuthAPI.Models.Dto;

namespace BlueSaga.Services.AuthAPI.Services.IServices;

public interface IAuthService
{
    public Task<string> Register(RegistrationRequestDto registrationRequestDto);
    public Task<LoginResponseDto> Login(LoginRequestDto loginRequestDto);
    public Task<bool> AssignRole(string email, string roleName);
}