using WarehouseSystem.Application.DTOS;

namespace WarehouseSystem.Interfaces
{
    public interface ITransactionTypeSevice
    {
        Task<IEnumerable<TransactionTypeDto>> GetAllAsync();
        Task<TransactionTypeDto?> GetByIdAsync(int id);

        Task<TransactionTypeDto> CreateAsync(TransactionTypeCreateDto transactionTypeCreateDto);
        Task<bool> UpdateAsync(int id,TransactionTypeCreateDto transactionTypeCreateDto);
        Task<bool> DeleteAsync(int id);
    }
}
