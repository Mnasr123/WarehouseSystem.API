using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseSystem.Domain.Entities
{
    public class Warehouse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int WarehouseTypeId { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int CreateByUserId {  get; set; }


        public User? CreateByUser { get; set; }
        [ForeignKey("WarehouseTypeId")]
        public WarehouseType? WarehouseType { get; set; }
        public ICollection<StockSummary>? stockSummaries { get; set; }
        public ICollection<InventoryRecord>? InventoryRecords { get; set; }
    }
}
