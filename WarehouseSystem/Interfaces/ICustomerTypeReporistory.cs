using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Interfaces
{
    public interface ICustomerTypeReporistory
    {

        Task  AddTypeAsync(CustomerType type);
        Task  UpdateTypeAsync(CustomerType type);
        Task DeleteTypeAsync(CustomerType type);

        Task<CustomerType?> GetTypeByIdAsync(int id);
        Task<IEnumerable<CustomerType>> GetAllAsync();

        Task SaveChangeAsync();
    }
}
