namespace WarehouseSystem.Application.DTOS
{
    public class PurchaseInvoiceDto
    {
      
       
        public int SupplierId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int WarehouseId { get; set; }


        public List<PurchaseInvoiceItemDto>? Items { get; set; }
        public decimal TotalAmount => (Items?.Sum(c => c.Quantity * c.UnitPrice)) ?? 0;

    }
}
