namespace WarehouseSystem.Application.DTOS
{
    public class InventoryRecordItemDto
    {
        public int ItemId { get; set; }
        public decimal Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal CostPrice { get; set; }

        public string? BatchNo { get; set; }
    }
}
