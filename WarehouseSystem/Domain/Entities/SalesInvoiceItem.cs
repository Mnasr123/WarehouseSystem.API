namespace WarehouseSystem.Domain.Entities
{
    public class SalesInvoiceItem
    {
        public int Id { get; set; }
        public int SalesInvoiceId { get; set; }
        public int ItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal Total { get; set; }
        public decimal Price { get; set; }
        public decimal Cost {  get; set; }  
        public int WarehouseId { get; set; }

        public Warehouse? Warehouse { get; set; } 
        public Item? Item { get; set; }
        public SalesInvoice? SalesInvoice { get; set; }
    }
}
