using BlueSaga.Services.ProductAPI.Model;

namespace BlueSaga.Services.ProductAPI.Services.IServices;

public interface IProductService
{
    public Task<IEnumerable<Product>> GetProducts();
    public Task<(int TotalItems, List<Product>)> GetPaginatedProducts(int currentPage, int pageSize);
    public Task<Product?> GetProductById(int productId);
    public Task<Product?> GetProductByName(string name);
    public Task<Product> CreateProduct(Product product);
    public Task<Product> UpdateProduct(Product product);
    public Task<bool> DeleteProduct(int productId);
}