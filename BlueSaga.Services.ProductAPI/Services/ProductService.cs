using BlueSaga.Services.ProductAPI.Data;
using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace BlueSaga.Services.ProductAPI.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _dbContext;

    public ProductService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .ToListAsync();
    }

    public async Task<(int TotalItems, List<Product>)> GetPaginatedProducts(int currentPage, int pageSize)
    {
        //Fetching paginated data
        var query = _dbContext.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .AsQueryable();

        var totalItems = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.ProductId) 
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (totalItems, items);
    }

    public async Task<Product?> GetProductById(int productId)
    {
        return await _dbContext.Products
            .Include(p => p.Category)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }

    public async Task<Product?> GetProductByName(string name)
    {
        return await _dbContext.Products.FirstOrDefaultAsync(p => p.ProductName == name);
    }

    public async Task<Product> CreateProduct(Product product)
    {
        await _dbContext.Products.AddAsync(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

    public async Task<Product> UpdateProduct(Product product)
    {
        var existingProduct = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (existingProduct == null)
            throw new Exception("Product not found");

        existingProduct.ProductName = product.ProductName;
        existingProduct.Description = product.Description;
        existingProduct.CategoryId = product.CategoryId;
        existingProduct.ProductImageUrl = product.ProductImageUrl;
        existingProduct.Price = product.Price;

        await _dbContext.SaveChangesAsync();

        return existingProduct;
    }

    public async Task<bool> DeleteProduct(int productId)
    {
        var product = await _dbContext.Products
            .FirstOrDefaultAsync(p => p.ProductId == productId);

        if (product == null)
            throw new Exception("Product not found");

        _dbContext.Products.Remove(product);
        await _dbContext.SaveChangesAsync();

        return true;
    }
}