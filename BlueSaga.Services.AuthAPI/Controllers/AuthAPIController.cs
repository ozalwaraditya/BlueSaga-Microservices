using System.IdentityModel.Tokens.Jwt;
using BlueSaga.Services.AuthAPI.Models;
using BlueSaga.Services.AuthAPI.Models.Dto;
using BlueSaga.Services.AuthAPI.Services.IServices;
using BlueSaga.Services.AuthAPI.Utility;
using Microsoft.AspNetCore.Mvc;

namespace BlueSaga.Services.AuthAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthAPIController : ControllerBase
{
    private readonly IAuthService _authService;
    private ResponseDto _responseDto;
    private readonly IRabbitMQEventPublisher  _eventPublisher;
    
    public AuthAPIController(IAuthService authService, IRabbitMQEventPublisher  eventPublisher)
    {
        _authService = authService;
        _responseDto = new ResponseDto();
        _eventPublisher = eventPublisher;
    }
    
    [HttpPost]
    [Route("register")]
    public async Task<ResponseDto> Register([FromBody] RegistrationRequestDto registrationRequestDto)
    {

        if (!ModelState.IsValid)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Invalid input data";
            return _responseDto;
        }

        var result = await _authService.Register(registrationRequestDto);
    
        if (string.IsNullOrEmpty(result))
        {
            _responseDto.Message = "User registered successfully";
            
            _eventPublisher.PublishEvent(new EventPayload()
            {
                EventType = SD.UserRegistered,
                UserId = "new_user_id",
                Data = registrationRequestDto.Email + " registered!!"
            });
            return _responseDto;
        }
        else
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = result;
            return _responseDto;
        }
    }

    [HttpPost]
    [Route("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
    {
        try
        {
            var response = await _authService.Login(loginRequestDto);
            if (response == null || !string.IsNullOrEmpty(response.ErrorMessage))
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = !string.IsNullOrEmpty(response?.ErrorMessage) ? response.ErrorMessage :   "Invalid login request";
                return BadRequest(_responseDto);
            }
                
            Response.ContentType = "application/json";
            Response.Cookies.Append(
                SD.AccessToken,
                response.Token,
                new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false, 
                    SameSite = SameSiteMode.Lax, 
                    Path = "/",
                    Domain = "localhost",
                }
            );
            
            _eventPublisher.PublishEvent(new EventPayload()
            {
                EventType = SD.UserLoggined,
                UserId = response.User.Id, 
                Data = $"{response.User.Email} logged in!!" 
            });
            
            _responseDto.Response = response;
            return Ok(_responseDto);
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
            return BadRequest(_responseDto);
        }
    }

    [HttpPost]
    [Route("logout")]
    public IActionResult Logout()
    {
        try
        {
            
            var userId = User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            var userEmail = User.FindFirst(JwtRegisteredClaimNames.Email)?.Value;

            Response.Cookies.Delete(SD.AccessToken,  new CookieOptions
            {
                HttpOnly = true,
                Secure = true,              
                SameSite = SameSiteMode.None,
                Path = "/"
            });
            
                _eventPublisher.PublishEvent(new EventPayload()
                {
                    EventType = SD.UserLoggedOut,
                    UserId = "user_id",
                    Data = $"{userEmail ?? "User"} logged out!!"
                });
            
            return Ok(new
            {
                IsSuccess = true,
                Message = "Logout successfully"
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                IsSuccess = false,
                Message = ex.Message
            });
        }
    }

    [HttpPost]
    [Route("assignRole")]
    public async Task<IActionResult> AssignRole([FromBody] RegistrationRequestDto registrationRequestDto)
    {
        if (string.IsNullOrEmpty(registrationRequestDto.Email) || string.IsNullOrEmpty(registrationRequestDto.Role))
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Invalid email or role name";
            return BadRequest(_responseDto);
        }
        var assignRole = await _authService.AssignRole(registrationRequestDto.Email, registrationRequestDto.Role);
        if (!assignRole)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = "Something went wrong";
            return BadRequest(_responseDto);
        }
        return Ok(_responseDto);
    }
}