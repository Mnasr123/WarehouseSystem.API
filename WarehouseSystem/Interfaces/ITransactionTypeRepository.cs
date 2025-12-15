using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Interfaces
{
    public interface ITransactionTypeRepository 
    {

        Task AddAsync(TransactionType transactionType);
        Task UpdateAsync(TransactionType transactionType);
        Task DeleteAsync(TransactionType transactionType);
        Task<IEnumerable<TransactionType>> GetAllAsync();
        Task<TransactionType?> GetByIdAsync(int  id);
        Task SaveChangesAsync();
    }
}
