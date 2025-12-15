using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseSystem.Domain.Entities
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // Unique
        public int CategoryId { get; set; }
        public string Unit { get; set; } = string.Empty;
        public double DefaultPrice { get; set; }
        public double PurchasePrice { get; set; }
        public double ReorderLevel { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedByUserId { get; set; }
        
        public Category?  Category { get; set; }
        
          
        public User? UpdatedByUser { get; set; }
        public ICollection<InventoryRecordItem>? inventoryRecordItems { get; set; }
        public ICollection<StockSummary>? StockSummaries { get; set; }
        public ICollection<PurchaseInvoiceItem>? PurchaseInvoiceItems { get; set; }

    }
}
