using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseSystem.Domain.Entities
{
    public class PurchaseInvoiceItem
    {
        public int Id { get; set; }
        public int PurchaseInvoiceId { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        //[ForeignKey("PurchaseInvoiceId")]
        public PurchaseInvoice? PurchaseInvoice { get; set; } 
        public Item? Item { get; set; }
    }
}
