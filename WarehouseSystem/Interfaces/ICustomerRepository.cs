using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Interfaces
{
    public interface ICustomerRepository
    {
        Task CreateAsync (Customer customer);
        Task UpdateAsync (Customer customer);
        Task DeleteAsync (Customer customer);
        Task<Customer?> GetByIdAsync (int id);
        Task<IEnumerable<Customer>> GetAllAsync ();
        Task SaveChangeAsync();
    }
}
