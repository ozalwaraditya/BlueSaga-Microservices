using AutoMapper;
using BlueSaga.Services.ProductAPI.Model.Dto;
using BlueSaga.Services.ProductAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BlueSaga.Services.ProductAPI.Controllers;

public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;
    private IMapper _mapper;
    private ResponseDto _responseDto;
    
    public InventoryController(IInventoryService inventoryService, IMapper mapper)
    {
        _inventoryService = inventoryService;
        _responseDto = new ResponseDto();
        _mapper = mapper;
    }
    
    // GET
    [HttpGet]
    [Route("/inventory")]
    public async Task<ResponseDto> Index(int currentPage, int pageSize)
    {
        try
        {
            var paginatedInvetory = await _inventoryService.GetPaginatedInvetory(currentPage, pageSize);
            _responseDto.Message = "Inventory fetched successfully";
            _responseDto.Response = new
            {
                Items = _mapper.Map<IEnumerable<InventoryDto>>(paginatedInvetory.Item2),
                totalItems = paginatedInvetory.TotalItems,
            };
            return _responseDto;
        }
        catch (Exception e)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = e.Message;
        }

        return _responseDto;
    }


    [HttpGet]
    [Route("/inventory/{productId}")]
    public async Task<ResponseDto> GetInventory(int productId)
    {
        try
        {
            var inventory = await _inventoryService.GetInventoryByProductId(productId);

            if (inventory == null)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Inventory not found";
            }
            
            _responseDto.Response = _mapper.Map<InventoryDto>(inventory);
            _responseDto.Message = "Inventory fetched successfully";
        }
        catch (Exception e)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = e.Message;
        }
        return _responseDto;
    }


    [HttpPost]
    [Route("/reserve-product/{productId:int}")]
    public async Task<ResponseDto> Reserve(int productId, int reserveQuantity)
    {
        try
        {
            var reserveProduct = await _inventoryService.Reserve(productId, reserveQuantity);
            if (!reserveProduct)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Product did not reserve";
            }
            
            _responseDto.Message = "Product reserved";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }    
    
    [HttpPost]
    [Route("/deduct-product/{productId:int}")]
    public async Task<ResponseDto> Deduct(int productId, int deductQuantity)
    {
        try
        {
            var reserveProduct = await _inventoryService.Deduct(productId, deductQuantity);
            if (!reserveProduct)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Product not deducted.";
            }
            
            _responseDto.Message = "Product deducted.";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }    
    
    [HttpPost]
    [Route("/release-product/{productId:int}")]
    public async Task<ResponseDto> Release(int productId, int releaseQuantity)
    {
        try
        {
            var reserveProduct = await _inventoryService.Release(productId, releaseQuantity);
            if (!reserveProduct)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Product not released.";
            }
            
            _responseDto.Message = "Product released.";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }

        return _responseDto;
    }


    [HttpPost]
    [Route("/add-stock/{productId:int}")]
    public async Task<ResponseDto> AddProduct(int productId, int quantity)
    {try
        {
            var reserveProduct = await _inventoryService.AddStock(productId, quantity);
            if (!reserveProduct)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Stock quantity could not be added.";
            }
            
            _responseDto.Message = "Stock added.";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        return _responseDto;
    }
    
}