namespace WarehouseSystem.Domain.Entities
{
    public class InventoryRecord
    {
        public int Id { get; set; }
       
        public int WarehouseId { get; set; }
      
        public int TransactionTypeId { get; set; }  // + أو − حسب TransactionType
        public DateTime Date { get; set; }  
        public string? Notes { get; set; }
        public string InventoryNo { get; set; } = string.Empty;
        public int CreateByUserId {  get; set; }
     
        public User? CreateByUser { get; set; }
        public Warehouse? Warehouse { get; set; }

        public TransactionType? TransactionType { get; set; }

        public List<InventoryRecordItem> InventoryRecordItems { get; set; } = new();
    }
}
