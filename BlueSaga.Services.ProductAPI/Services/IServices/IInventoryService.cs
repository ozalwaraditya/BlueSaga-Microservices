using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Model.Dto;

namespace BlueSaga.Services.ProductAPI.Services.IServices;

public interface IInventoryService
{
    public Task<IEnumerable<Inventory>> GetAllInventory();
    public Task<(int TotalItems, List<Inventory>)> GetPaginatedInvetory(int currentPage, int pageSize);
    public Task<Inventory?> GetInventoryByProductId(int productId);
    public Task<bool> Reserve(int productId, int new_stock);
    public Task<bool> Release(int productId, int releaseQuantity);
    public Task<bool> Deduct(int productId,int deductQuantity);
    public Task<bool> AddStock(int productId, int quantity);
}