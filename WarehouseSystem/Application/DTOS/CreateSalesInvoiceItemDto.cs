namespace WarehouseSystem.Application.DTOS
{
    public class CreateSalesInvoiceItemDto
    {
        public int? Id { get; set; }
        public int SalesInvoiceId { get; set; }
        public int ItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Total => (Qty*Price);
        public decimal Price { get; set; }
        public decimal Cost { get; set; }
        public int WarehouseId { get; set; }
    }
}
