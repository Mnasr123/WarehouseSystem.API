using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class TransactionTypeRepository(AppDbContext dbContext) : ITransactionTypeRepository
    {
        private readonly AppDbContext dbContext = dbContext;

        public async Task AddAsync(TransactionType transactionType)
        {
         await  dbContext.Set<TransactionType>().AddAsync(transactionType);
             
        }

        public async Task DeleteAsync(TransactionType transactionType)
        {
            dbContext.Set<TransactionType>().Remove(transactionType);
           await Task.CompletedTask;
          
        }

        public async Task<IEnumerable<TransactionType>> GetAllAsync()=>
          await  dbContext.Set<TransactionType>().AsNoTracking().ToListAsync();
             
        public async Task<TransactionType?> GetByIdAsync(int id)=>
        
          await  dbContext.Set<TransactionType>().FindAsync(id);
         

        public async Task SaveChangesAsync()
        {
          await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(TransactionType transactionType)
        {
             dbContext.Set<TransactionType>().Update(transactionType);
            await Task.CompletedTask;
        }
    }
}
