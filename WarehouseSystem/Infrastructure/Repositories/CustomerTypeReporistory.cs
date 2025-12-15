using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class CustomerTypeReporistory(AppDbContext dbContext) : ICustomerTypeReporistory
    {
        private readonly AppDbContext dbContext = dbContext;

        public  async Task AddTypeAsync(CustomerType type)
        {
           await dbContext.Set<CustomerType>().AddAsync(type);
          
        }

        public async Task DeleteTypeAsync(CustomerType type)
        {
            dbContext.Set<CustomerType>().Remove(type);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<CustomerType>> GetAllAsync() => await dbContext.Set<CustomerType>().Include(a=>a.CreatedBy)
             .AsNoTracking().ToListAsync();

        public  async Task<CustomerType?> GetTypeByIdAsync(int id) => await dbContext.Set<CustomerType>().Include(a => a.CreatedBy)
              .SingleOrDefaultAsync(s=>s.Id==id);
        public async Task SaveChangeAsync()
        {
            await dbContext.SaveChangesAsync();
        }
        

        public async Task UpdateTypeAsync(CustomerType type)
        {
            dbContext.Set<CustomerType>().Update(type);
            await Task.CompletedTask;
        }
    }
}
