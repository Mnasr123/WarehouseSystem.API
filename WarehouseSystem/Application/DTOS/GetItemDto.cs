using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class GetItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; // Unique
 
        public int? CategoryId { get; set; }
        public string? Category { get; set; } 
       


        public string Unit { get; set; } = string.Empty;
        public decimal DefaultPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ReorderLevel { get; set; }
        public bool IsActive { get; set; } 
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedByUser { get; set; }
        
    }
}
