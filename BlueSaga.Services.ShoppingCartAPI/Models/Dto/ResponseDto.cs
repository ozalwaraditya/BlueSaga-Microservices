namespace BlueSaga.Services.ShoppingCartAPI.Models.Dto;

public class ResponseDto
{
    public bool IsSuccess { get; set; } = true;
    public object? Response { get; set; }
    public string Message { get; set; } = string.Empty;
}