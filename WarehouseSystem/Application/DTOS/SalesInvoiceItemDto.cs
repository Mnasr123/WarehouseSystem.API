namespace WarehouseSystem.Application.DTOS
{
    public class SalesInvoiceItemDto
    {  
        public int Id { get; set; }
        public string? SalesInvoice { get; set; }
        public string? Item { get; set; }
        public decimal Qty { get; set; }
        public decimal Total { get; set; }
        public decimal Price { get; set; }
        public decimal Cost {  get; set; }  
        public string? Warehouse { get; set; }
    }
}
