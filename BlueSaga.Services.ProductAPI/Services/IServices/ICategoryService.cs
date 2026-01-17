using BlueSaga.Services.ProductAPI.Model;

namespace BlueSaga.Services.ProductAPI.Services.IServices;

public interface ICategoryService
{
    public Task<IEnumerable<Category>> GetAllCategories();
    public Task<(int TotalItems, List<Category> Categories)> GetPaginatedCategories(int currentPage, int pageSize);
    public Task<Category?> GetCategoryById(int id);
    public Task<Category> CreateCategory(Category category);
    public Task<Category> UpdateCategory(Category category);
    public Task<bool> DeleteCategory(int categoryId);
}