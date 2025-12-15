using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task DeleteAsync(Category category);
        Task<Category?> GetByIdAsync (int id);
        Task SaveChangesAsync();



    }
}
