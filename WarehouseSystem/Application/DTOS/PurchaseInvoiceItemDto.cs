using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class PurchaseInvoiceItemDto
    {
       

        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

      
    }
}
