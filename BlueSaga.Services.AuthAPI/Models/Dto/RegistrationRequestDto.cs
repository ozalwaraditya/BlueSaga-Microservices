using BlueSaga.Services.AuthAPI.Utility;

namespace BlueSaga.Services.AuthAPI.Models.Dto;

public class RegistrationRequestDto
{
    public string Name { get; set; }
    public string Email  { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    public string? Role { get; set; } = SD.Customer_Role;
}