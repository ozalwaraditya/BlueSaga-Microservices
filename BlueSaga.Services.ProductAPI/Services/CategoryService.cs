using BlueSaga.Services.ProductAPI.Data;
using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.ProductAPI.Services;


public class CategoryService : ICategoryService
{
    private AppDbContext _dbContext;

    public CategoryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Category>> GetAllCategories()
    {
        try
        {
            return await _dbContext.Categories.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("Error fetching categories", ex);
        }
    }

    public async Task<(int TotalItems, List<Category> Categories)>
        GetPaginatedCategories(int currentPage, int pageSize)
    {
        var result = await _dbContext.Categories
            .GroupBy(_ => 1)
            .Select(g => new
            {
                TotalItems = g.Count(),
                Categories = g
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList()
            })
            .FirstOrDefaultAsync();

        return result == null
            ? (0, new List<Category>())
            : (result.TotalItems, result.Categories);
    }


    public async Task<Category?> GetCategoryById(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid category ID", nameof(id));
        
        return await _dbContext.Categories.FindAsync(id);
    }


    public async Task<Category> CreateCategory(Category category)
    {
        try
        {
            await _dbContext.Categories.AddAsync(category);
            await _dbContext.SaveChangesAsync();
            return category;
        }
        catch (Exception ex)
        {
            throw new Exception("Error creating category", ex);
        }
    }

    public async Task<Category> UpdateCategory(Category categoryDto)
    {
        ArgumentNullException.ThrowIfNull(categoryDto);
    
        var category = await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryDto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException($"Category with ID {categoryDto.CategoryId} not found");

        category.CategoryName = categoryDto.CategoryName;
        await _dbContext.SaveChangesAsync();

        return category;
    }


    public async Task<bool> DeleteCategory(int categoryId)
    {
        try
        {
            if (await _dbContext.Products.AnyAsync(p => p.CategoryId == categoryId))
                throw new Exception("Cannot delete category with existing products");

            var category = await _dbContext.Categories
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

            if (category == null)
                return false;

            _dbContext.Categories.Remove(category);
            await _dbContext.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("Error deleting category", ex);
        }
    }

}