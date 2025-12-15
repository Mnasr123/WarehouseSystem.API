using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class CreateSalesInvoiceDto
    {
      
       public int? SalesInvoiceId { get; set; } 
      
        public int CustomerId { get; set; }
       

        public decimal Total  => (CreateSalesInvoiceItemDtos?.Sum(c => c.Qty * c.Price)) ?? 0;
        public decimal Tax => (CreateSalesInvoiceItemDtos?.Sum(c => c.Qty * c.Price)) * 14 / 100 ?? 0;
        public decimal Disc { get; set; }

     

        public List<CreateSalesInvoiceItemDto>? CreateSalesInvoiceItemDtos { get; set; } = new();
    }
}
