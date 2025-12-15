using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class PurchaseInvoiceItemReadDto
    {
        public int Id { get; set; }
        public string? PurchaseInvoice { get; set; }
        public string? Item { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        
    }
}
