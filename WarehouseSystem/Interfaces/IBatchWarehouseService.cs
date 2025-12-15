using WarehouseSystem.Application.DTOS;

namespace WarehouseSystem.Interfaces
{
    public interface IBatchWarehouseService
    {
        Task<BatchWarehouseDto> CreateAsync(CreateBatchWarehouseDto createBatchWarehouseDto);
        Task<bool> UpdateAsync(int id,CreateBatchWarehouseDto createBatchWarehouseDto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<BatchWarehouseDto>> GetAsync();


        Task<BatchWarehouseDto?> GetByIdAsync(int id);
    }
}
