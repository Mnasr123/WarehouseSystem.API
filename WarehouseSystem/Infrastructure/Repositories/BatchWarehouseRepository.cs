using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class BatchWarehouseRepository(AppDbContext dbContext) : IBatchWarehouseRepository
    {
        private readonly AppDbContext dbContext = dbContext;

        public async Task AddAsync(BatchWarehouse batchWarehouse)
        {
           await dbContext.Set<BatchWarehouse>().AddAsync(batchWarehouse);
           
             
        }

        public async Task DeleteAsync(BatchWarehouse batchWarehouse)
        {
            dbContext.Set<BatchWarehouse>().RemoveRange(batchWarehouse);
           await Task.CompletedTask;
        }

        public async Task<IEnumerable<BatchWarehouse>> GetAllAsync()
        {
            return await dbContext.Set<BatchWarehouse>()
                 .Include(x => x.Item)
                 .Include(x => x.Warehouse)
                 .Include(x => x.UserCreate)
                 .AsNoTracking()
                 .ToListAsync();

        }
        public async Task<BatchWarehouse?> GetBatchById(int id)
        {
            return await dbContext.Set<BatchWarehouse>()
                 .Include(x => x.Item)
                 .Include(x => x.Warehouse)
                 .Include(x => x.UserCreate)
                .SingleOrDefaultAsync(x => x.Id == id);

        }

       

        public async Task SaveChangeAsync()
        {
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(BatchWarehouse batchWarehouse)
        {
            dbContext.Set<BatchWarehouse>().Update(batchWarehouse);
            await Task.CompletedTask;
        }
    }
}
