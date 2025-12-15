using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseSystem.Domain.Entities
{
    public class PurchaseInvoice
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public DateTime Date { get; set; } 
        public decimal TotalAmount { get; set; }
        public int CreatedByUserId { get; set; }
        public int WarehouseId { get; set; }
        // Navigation
        public User? CreatedByUser { get; set; }
        public Supplier? Supplier { get; set; }
        public Warehouse? Warehouse { get; set; }
        public List<PurchaseInvoiceItem> PurchaseInvoiceItems { get; set; } = new();

    }
}
