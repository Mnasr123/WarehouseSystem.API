namespace WarehouseSystem.Domain.Entities
{
    public class StockSummary
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public int WarehouseId { get; set; }
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        public decimal CurrentStock => TotalIn - TotalOut;

        public Item? Item { get; set; }
        public Warehouse? Warehouse { get; set; }
    }
}
