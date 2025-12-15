namespace WarehouseSystem.Application.DTOS
{
    public class WarehouseDto
    {
    
        public string Name { get; set; } = string.Empty;
        public int WarehouseTypeId { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public DateTime? CreatedDate { get; set; }=DateTime.Now;
         


    }
}
