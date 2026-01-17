using System.Reflection;
using BlueSaga.Services.AuthAPI.Data;
using BlueSaga.Services.AuthAPI.Models;
using BlueSaga.Services.AuthAPI.Models.Dto;
using BlueSaga.Services.AuthAPI.Services.IServices;
using BlueSaga.Services.AuthAPI.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.AuthAPI.Services;

public class AuthService : IAuthService
{
    public readonly AppDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    
    public AuthService(AppDbContext dbContext,  UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IJwtTokenGenerator jwtTokenGenerator)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    
    public async Task<string> Register(RegistrationRequestDto registrationRequestDto)
    {
        ApplicationUser user = new ApplicationUser()
        {
            UserName = registrationRequestDto.Email,
            Email = registrationRequestDto.Email,
            NormalizedUserName = registrationRequestDto.Email.ToUpper(),
            Name = registrationRequestDto.Name,
            PhoneNumber = registrationRequestDto.PhoneNumber,
        };
        
        try
        {
            var result = await _userManager.CreateAsync(user, registrationRequestDto.Password);
        
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, SD.Customer_Role);
                
                var registeredUser = await _dbContext.ApplicationUsers
                    .FirstOrDefaultAsync(x => x.Email == registrationRequestDto.Email);

                if (registeredUser == null)
                {
                    return "User created but not found in database";
                }

                UserDto userDto = new UserDto()
                {
                    Id = registeredUser.Id,
                    Email = registeredUser.Email,
                    Name = registeredUser.Name,
                    PhoneNumber = registeredUser.PhoneNumber,
                };

                
                return "";
            }
            else
            {
                return result.Errors.FirstOrDefault()?.Description ?? "Registration failed";
            }
        }
        catch (Exception ex)
        {
            return $"Error during registration: {ex.Message}";
        }
    }


    public async Task<LoginResponseDto> Login(LoginRequestDto loginRequestDto)
    {
        var user = await _dbContext.ApplicationUsers
            .FirstOrDefaultAsync(x => x.Email.ToLower() == loginRequestDto.UserName.ToLower());

        if (user == null)
        {
            return new LoginResponseDto()
            {
                User = null,
                Token = null,
                ErrorMessage = "User not found"
            };
        }

        bool isValid = await _userManager.CheckPasswordAsync(user, loginRequestDto.Password);

        if (!isValid)
        {
            return new LoginResponseDto()
            {
                User = null,
                Token = null,
                ErrorMessage =  "Wrong credentials"
            };
        }
        
        // Create token
        var token = await _jwtTokenGenerator.GenerateToken(user);
        
        var roles = await _userManager.GetRolesAsync(user);
        // Password is correct, return user details
        UserDto userDto = new UserDto()
        {
            Id = user.Id,
            Email = user.Email,
            Name = user.Name,
            PhoneNumber = user.PhoneNumber,
            Roles = roles.ToList()
        };

        return new LoginResponseDto()
        {
            User = userDto,
            Token = token  
        };
    }

    public async Task<bool> AssignRole(string email, string roleName)
    {
        var user = _dbContext.ApplicationUsers.FirstOrDefault(x => x.Email.ToLower() == email.ToLower());

        if (user != null)
        {
            if (!_roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
            {
                // create role if not exists
                _roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
            }
            
            await _userManager.AddToRoleAsync(user, roleName);
            return true;
        }
        return false;
    }
}