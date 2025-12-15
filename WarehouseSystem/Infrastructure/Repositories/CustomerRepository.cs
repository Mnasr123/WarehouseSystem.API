using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class CustomerRepository(AppDbContext dbContext) : ICustomerRepository
    {
        private readonly AppDbContext dbContext = dbContext;

        public async Task CreateAsync(Customer customer)
        {
            await dbContext.Set<Customer>().AddAsync(customer);
            
        }

        public async Task DeleteAsync(Customer customer)
        {
              dbContext.Set<Customer>().Remove(customer);
            await Task.CompletedTask;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()=>
       
             await dbContext.Set<Customer>().Include(a=>a.CreatedBy)
                .Include(a=>a.CustomerType).AsNoTracking().ToListAsync();



        public async Task<Customer?> GetByIdAsync(int id) =>


            await dbContext.Set<Customer>().Include(a => a.CreatedBy)
                .Include(a => a.CustomerType).FirstOrDefaultAsync(a => a.Id == id);
       

        public async Task SaveChangeAsync()
        {
            await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Customer customer)
        {
           dbContext.Set<Customer>().Update(customer);
            await Task.CompletedTask;
        }
    }
}
