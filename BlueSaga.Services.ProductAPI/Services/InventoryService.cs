using BlueSaga.Services.ProductAPI.Data;
using BlueSaga.Services.ProductAPI.Model;
using BlueSaga.Services.ProductAPI.Services.IServices;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BlueSaga.Services.ProductAPI.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _dbContext;
    
    public InventoryService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public async Task<IEnumerable<Inventory>> GetAllInventory()
    {
        return await _dbContext.Inventories.ToListAsync();
    }

    public async Task<(int TotalItems, List<Inventory>)> GetPaginatedInvetory(int currentPage, int pageSize)
    {
        var response = await _dbContext.Inventories.Include(i => i.Product)
            .GroupBy(_ => 1)
            .Select(c => new
            {
                TotalItems = c.Count(),
                Items = c.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList()
            }).FirstOrDefaultAsync();
        
        return response == null ? 
            (0, new List<Inventory>()) :
            (response.TotalItems, response.Items);
    }


    public async Task<Inventory?> GetInventoryByProductId(int productId)
    {
        return await _dbContext.Inventories.FirstOrDefaultAsync(inventory => inventory.ProductId == productId);
    }

    public async Task<bool> Reserve(int productId, int newStock)
    {
        try
        {
            using (var con = new NpgsqlConnection(DatabaseHelper.ConnectionString))
            {
                await con.OpenAsync();  

                var query = @"
                UPDATE inventory
                SET reserved_quantity = reserved_quantity + @newStock,
                    latest_update = NOW()
                WHERE product_id = @productId
                  AND stock_quantity >= (reserved_quantity + @newStock);
            ";

                using (var cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@newStock", newStock);
                    cmd.Parameters.AddWithValue("@productId", productId);

                    int rowsAffected = await cmd.ExecuteNonQueryAsync();

                    return rowsAffected == 1;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> Release(int productId, int releaseQuantity)
    {
        try
        {
            if (productId <= 0 || releaseQuantity <= 0) 
            {
                Console.WriteLine("Invalid parameters.");
                return false;
            }

            using (var connection = new NpgsqlConnection(DatabaseHelper.ConnectionString))
            {
                await connection.OpenAsync();

                var query = $@"
                UPDATE inventory
                SET reserved_quantity = reserved_quantity - {releaseQuantity}
                WHERE product_id = {productId}
                  AND reserved_quantity >= {releaseQuantity};
            ";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    return rowsAffected > 0; 
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Release: {ex.Message}");
            throw;
        }
    }
    
    public async Task<bool> Deduct(int productId, int deductQuantity)
    {
        try
        {
            if (productId <= 0 || deductQuantity <= 0) 
            {
                Console.WriteLine("Invalid parameters.");
                return false;
            }

            using (var connection = new NpgsqlConnection(DatabaseHelper.ConnectionString))
            {
                await connection.OpenAsync();

                var query = $@"
                    UPDATE inventory
                    SET reserved_quantity = reserved_quantity - {deductQuantity},
                        stock_quantity = stock_quantity - {deductQuantity}
                    WHERE product_id = {productId}
                      AND reserved_quantity >= {deductQuantity}
                      AND stock_quantity >= {deductQuantity};
                ";

                using (var command = new NpgsqlCommand(query, connection))
                {
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    return rowsAffected > 0; 
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in Deduct: {ex.Message}");
            throw;
        }
    }

    public async Task<bool> AddStock(int productId, int quantity)
    {
        try
        {
            if (productId <= 0 || quantity <= 0)
            {
                Console.WriteLine("Invalid product ID or quantity.");
                return false;
            }

            var query = 
                @"
                    UPDATE inventory
                    SET stock_quantity = stock_quantity + @quantity
                    WHERE product_id = @productId;
                ";

            using (var connection = new NpgsqlConnection(DatabaseHelper.ConnectionString))
            {
                await connection.OpenAsync();  // Open connection asynchronously

                using (var command = new NpgsqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@quantity", quantity);
                    command.Parameters.AddWithValue("@productId", productId);

                    int rowsAffected = await command.ExecuteNonQueryAsync();

                    return rowsAffected > 0;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in AddStock: {ex.Message}");
            return false;
        }
    }
}