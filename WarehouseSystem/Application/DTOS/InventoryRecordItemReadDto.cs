namespace WarehouseSystem.Application.DTOS
{
    public class InventoryRecordItemReadDto
    {
        public int Id { get; set; }
        public string? InventoryRecord { get; set; }
        public string? Item { get; set; }
        public decimal Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal CostPrice { get; set; }

        public string? BatchNo { get; set; }

    }
}
