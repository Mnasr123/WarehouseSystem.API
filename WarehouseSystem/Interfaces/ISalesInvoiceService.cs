using WarehouseSystem.Application.DTOS;

namespace WarehouseSystem.Interfaces
{
    public interface ISalesInvoiceService
    {
        Task<SalesInvoiceDto> CreateAsync(CreateSalesInvoiceDto createSalesInvoiceDto);
        Task<IEnumerable<SalesInvoiceDto>> GetAsync();
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateAsync(CreateSalesInvoiceDto updateSalesInvoiceDto,int id);
        Task<SalesInvoiceDto> GetIdAsync(int id);

    }
}
