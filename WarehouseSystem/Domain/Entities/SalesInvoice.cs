namespace WarehouseSystem.Domain.Entities
{
    public class SalesInvoice
    {
        public int Id { get; set; }
        public string? InvoiceNo { get; set; }
        public int UserId { get; set; }
        public int CustomerId {  get; set; }    
        public DateTime CreatedDate { get; set; }= DateTime.Now;

        public decimal Total {  get; set; }
        public decimal Disc {  get; set; }

        public decimal Tax {  get; set; }

        public decimal Net { get; set; }

        public User? User { get; set; }
        public Customer? Customer { get; set; }

        public List<SalesInvoiceItem> SalesInvoiceItems { get; set; } = new();
    }
}
