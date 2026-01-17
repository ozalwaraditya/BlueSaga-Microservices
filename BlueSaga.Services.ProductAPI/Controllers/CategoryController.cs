using AutoMapper;
using BlueSaga.Services.ProductAPI.Data;
using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Model.Dto;
using BlueSaga.Services.ProductAPI.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace BlueSaga.Services.ProductAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private AppDbContext _dbContext;
    private ICategoryService _categoryService;
    private IMapper _mapper;
    private ResponseDto _responseDto;

    public CategoryController(AppDbContext dbContext,ICategoryService categoryService,IMapper mapper)
    {
        _dbContext = dbContext;
        _categoryService = categoryService;
        _mapper = mapper;
        _responseDto = new ResponseDto();
    }

    [HttpGet]
    [Route("GetAllCategories")]
    public async Task<ResponseDto> GetAllCategories()
    {
        try
        {
            var categoryList = await _categoryService.GetAllCategories();
            
            _responseDto.Response = categoryList;
            _responseDto.Message = "Category list fetched successfully!!!";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        
        return _responseDto;
    }

    [HttpGet]
    [Route("GetPaginatedCategories")]
    public async Task<ResponseDto> GetPaginateCategory(int currentPage, int pageSize)
    {
        try
        {
            var paginatedCategories = await _categoryService.GetPaginatedCategories(currentPage, pageSize);

            _responseDto.Response = new
            {
                Items = _mapper.Map<IEnumerable<Category>>(paginatedCategories.Categories),
                totalItems = paginatedCategories.TotalItems,
            };
            
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        
        return _responseDto;
    }
    
    [HttpGet("GetCategoryById/{id:int}")]
    public async Task<ActionResult<ResponseDto>> GetCategoryById(int id)
    {
        var response = new ResponseDto();

        var category = await _categoryService.GetCategoryById(id);

        if (category == null)
        {
            response.IsSuccess = false;
            response.Message = $"Category with id {id} not found";
            return NotFound(response); // 404
        }

        response.Response = category;
        response.Message = "Category fetched successfully";
        return Ok(response); // 200
    }

    
    [HttpPost]
    [Route("CreateCategory")]
    public async Task<ResponseDto> CreateCategory([FromBody] CategoryDto categoryDto)
    {
        try
        {
            var cat =  _mapper.Map<Category>(categoryDto);
            var category = await _categoryService.CreateCategory(cat);
            
            _responseDto.Response = _mapper.Map<CategoryDto>(category);
            _responseDto.Message = "Category created successfully!!!";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        
        return _responseDto;
    }

    [HttpPut]
    [Route("UpdateCategory")]
    public async Task<ResponseDto> UpdateCategory([FromBody] CategoryDto categoryDto)
    {
        try
        {
            var category = await _categoryService.UpdateCategory(_mapper.Map<Category>(categoryDto));
            
            
            _responseDto.Response = _mapper.Map<CategoryDto>(category);
            _responseDto.Message = "Category updated successfully!!!";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        
        return _responseDto;
    }

    [HttpDelete("DeleteCategory/{categoryId:int}")]
    public async Task<ResponseDto> DeleteCategory(int categoryId)
    {
        try
        {
            var isCategoryDeleted = await _categoryService.DeleteCategory(categoryId);
            if (!isCategoryDeleted)
            {
                _responseDto.IsSuccess = false;
                _responseDto.Message = "Something went wrong!!!";
            }
            _responseDto.Message = "Category deleted successfully!!!";
        }
        catch (Exception ex)
        {
            _responseDto.IsSuccess = false;
            _responseDto.Message = ex.Message;
        }
        
        return _responseDto;
    }
}