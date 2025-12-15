namespace WarehouseSystem.Application.DTOS
{
    public class InventoryRecordReadDto
    {
        public int Id { get; set; }

        public string? Warehouse { get; set; }
        public string? InventoryNo { get; set; }  
        public string? TransactionType { get; set; }
        public DateTime Date { get; set; }
        public string? Notes { get; set; }

        public string? CreateByUser { get; set; }
        public List<InventoryRecordItemReadDto>? InventoryRecordItemReadDtos { get; set; } = new();
    }
}
