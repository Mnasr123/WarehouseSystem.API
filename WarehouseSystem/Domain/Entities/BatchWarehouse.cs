namespace WarehouseSystem.Domain.Entities
{
    public class BatchWarehouse
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public int ItemId {  get; set; }

        public decimal AddingStock {  get; set; }
        public decimal Stock {  get; set; }

        public decimal CostPrice   { get; set; }
        public DateTime DateCreate { get; set; }
        public int UserCreateId { get; set; }

        public Warehouse? Warehouse { get; set; }
        public Item? Item { get; set; }
        public User? UserCreate { get; set; }
    }
}
