namespace WarehouseSystem.Application.DTOS
{
    public class BatchWarehouseDto
    {
        public int Id { get; set; }
        public string? Warehouse { get; set; }
        public string? Item { get; set; }

        public decimal AddingStock { get; set; }
        public decimal Stock { get; set; }

        public decimal CostPrice { get; set; }
        public DateTime DateCreate { get; set; }
        public string? UserCreate { get; set; }
    }
}
