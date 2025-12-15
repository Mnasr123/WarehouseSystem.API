namespace WarehouseSystem.Application.DTOS
{
    public class WarehouseReadDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }  
        public string? WarehouseType { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? CreateByUser { get; set; }

    }
}
