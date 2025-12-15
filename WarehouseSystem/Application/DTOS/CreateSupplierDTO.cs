namespace WarehouseSystem.Application.DTOS
{
    public class CreateSupplierDTO
    {
      
        public string Name { get; set; }=string.Empty;
        public string? ContactInfo { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
    }
}
