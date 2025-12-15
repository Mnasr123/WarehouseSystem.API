namespace WarehouseSystem.Application.DTOS
{
    public class ItemDTO
    {
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty; 

        public int CategoryId { get; set; }
        public double PurchasePrice { get; set; }
        public string Unit { get; set; } = string.Empty;
        public double DefaultPrice { get; set; }
        public double ReorderLevel { get; set; }
        public bool IsActive { get; set; } 
        public DateTime? CreatedAt { get; set; }
      
    }
}
