using AutoMapper;
using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Model.Dto;
using BlueSaga.Services.ProductAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BlueSaga.Services.ProductAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IMapper _mapper;
    private ResponseDto _responseDto;

    public ProductController(IProductService productService, IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
        _responseDto = new ResponseDto();
    }

    [HttpGet("GetProducts")]
    public async Task<ResponseDto> GetProducts(int currentPage, int pageSize)
    {
        try
        {
            var paginatedProducts = await _productService.GetPaginatedProducts(currentPage, pageSize);
            _responseDto.Message = "Products fetched successfully";
            _responseDto.Response = new
            {
                Items = _mapper.Map<IEnumerable<ProductDto>>(paginatedProducts.Item2),
                totalItems = paginatedProducts.TotalItems,
            };
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }
    
    [HttpGet("{productId:int}")]
    public async Task<ResponseDto> GetProductById(int productId)
    {
        try
        {
            var product = await _productService.GetProductById(productId);
            
            if (product == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Product not found";
                return _responseDto;
            }
            
            _responseDto.Response = _mapper.Map<ProductDto>(product);
            _responseDto.Message = "Product fetched successfully";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

    [HttpGet("GetProductByName")]
    public async Task<ResponseDto> GetProductByName([FromQuery] string productName)
    {
        try
        {
            var product = await _productService.GetProductByName(productName);
            
            if (product == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Product not found";
                return _responseDto;
            }
            
            _responseDto.Response = product;
            _responseDto.Message = "Product fetched successfully";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

    [HttpPost("CreateProduct")]
    public async Task<ResponseDto> CreateProduct([FromBody] ProductDto productDto)
    {
        try
        {
            var product = _mapper.Map<Product>(productDto);
            var createdProduct = await _productService.CreateProduct(product);
            
            _responseDto.Response = createdProduct;
            _responseDto.Message = "Product created successfully";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

    [HttpPut("UpdateProduct")]
    public async Task<ResponseDto> UpdateProduct([FromBody] ProductDto productDto)
    {
        try
        {
            var product = _mapper.Map<Product>(productDto);
            var updatedProduct = await _productService.UpdateProduct(product);
            
            _responseDto.Response = updatedProduct;
            _responseDto.Message = "Product updated successfully";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }

    [HttpDelete("DeleteProduct/{productId:int}")]
    public async Task<ResponseDto> DeleteProduct(int productId)
    {
        try
        {
            var isDeleted = await _productService.DeleteProduct(productId);
            
            if (!isDeleted)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Product not found";
                return _responseDto;
            }
            
            _responseDto.Message = "Product deleted successfully";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }
}