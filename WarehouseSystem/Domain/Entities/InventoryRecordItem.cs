namespace WarehouseSystem.Domain.Entities
{
    public class InventoryRecordItem
    {
        public int Id { get; set; }
        public int InventoryRecordId { get; set; }
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }  

        public decimal Price { get; set; }

        public decimal CostPrice { get; set; }

        public string? BatchNo { get; set; }

        public InventoryRecord? InventoryRecord { get; set; }
        public Item? Item { get; set; }
    }
}
