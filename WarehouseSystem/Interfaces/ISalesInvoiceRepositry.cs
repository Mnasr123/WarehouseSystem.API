using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Interfaces
{
    public interface ISalesInvoiceRepositry
    {
        Task CreateAsync (SalesInvoice salesInvoice);
        Task<string> GenerateInvoiceNumber();
        Task DeleteAsync (SalesInvoice salesInvoice);
        Task<IEnumerable<SalesInvoice>> GetAsync();
        Task<SalesInvoice?> GetByIdAsync(int id);
        Task UpdateAsync(SalesInvoice salesInvoice);
        Task SaveChangeAsync();

    }
}
