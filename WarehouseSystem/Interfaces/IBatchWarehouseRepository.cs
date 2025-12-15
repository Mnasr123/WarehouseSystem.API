using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Interfaces
{
    public interface IBatchWarehouseRepository
    {
        Task AddAsync(BatchWarehouse batchWarehouse);
        Task UpdateAsync(BatchWarehouse batchWarehouse);
        Task DeleteAsync(BatchWarehouse batchWarehouse);

        Task<IEnumerable<BatchWarehouse>> GetAllAsync();
        Task<BatchWarehouse?> GetBatchById(int id);

        Task SaveChangeAsync();
       
    }
}
