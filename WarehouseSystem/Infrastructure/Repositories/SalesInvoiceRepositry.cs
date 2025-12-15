using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class SalesInvoiceRepositry(AppDbContext dbContext) : ISalesInvoiceRepositry
    {
        private readonly AppDbContext dbContext = dbContext;

        public async Task CreateAsync(SalesInvoice salesInvoice)
        {   
            
            await dbContext.Set<SalesInvoice>().AddRangeAsync(salesInvoice);
         
        }
       
        public async Task<string> GenerateInvoiceNumber()
        {
            var year = DateTime.UtcNow.Year;
            var count = await dbContext.Set<SalesInvoice>().CountAsync(i => i.CreatedDate.Year == year);
            var number = count + 1;

            return $"INV-{year}{number:D4}";
        }
        public async Task DeleteAsync(SalesInvoice salesInvoice)
        {
           
            if (salesInvoice.SalesInvoiceItems != null && salesInvoice.SalesInvoiceItems.Any())
            {
                dbContext.Set<SalesInvoiceItem>().RemoveRange(salesInvoice.SalesInvoiceItems);
            }

         
            dbContext.Set<SalesInvoice>().Remove(salesInvoice);

            await Task.CompletedTask;  
        }

        public async Task<IEnumerable<SalesInvoice>> GetAsync()
        {
             return await dbContext.Set<SalesInvoice>()
                .Include(x => x.User)
                .Include(x => x.Customer)
                .Include(x => x.SalesInvoiceItems)
                    .ThenInclude(i => i.Item)
                .Include(x => x.SalesInvoiceItems)
                    .ThenInclude(i => i.Warehouse).ToListAsync();
        }

        public async Task<SalesInvoice?> GetByIdAsync(int id)
        {
            
            return await dbContext.Set<SalesInvoice>()
                .Include(x => x.User)
                .Include(x => x.Customer)
                .Include(x => x.SalesInvoiceItems)
                    .ThenInclude(i => i.Item)
                .Include(x => x.SalesInvoiceItems)
                    .ThenInclude(i => i.Warehouse)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
 

        }

        public async Task SaveChangeAsync()
        {
           await dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(SalesInvoice salesInvoice)
        {
               dbContext.Set<SalesInvoice>().UpdateRange(salesInvoice);
            await Task.CompletedTask;
        }

       
    }
}
