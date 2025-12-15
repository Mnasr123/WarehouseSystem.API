using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class CategoryRepository(AppDbContext dbContext) : ICategoryRepository
    {
        private readonly AppDbContext dbContext = dbContext;

        public async Task AddAsync(Category category)
        {
            await dbContext.Set<Category>().AddAsync(category);
        }

        public async Task DeleteAsync(Category category)
        {
              dbContext.Set<Category>().Remove(category);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Category>> GetAllAsync() =>
          await dbContext.Set<Category>().AsNoTracking().ToListAsync();


        public async Task<Category?> GetByIdAsync(int id)=>
        
          await dbContext.Set<Category>().FindAsync(id);
        

        public async Task SaveChangesAsync()
        {
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
       
            dbContext.Set<Category>().Update(category);
            await Task.CompletedTask;
        }
    }
}
