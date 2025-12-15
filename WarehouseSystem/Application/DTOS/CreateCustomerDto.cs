namespace WarehouseSystem.Application.DTOS
{
    public class CreateCustomerDto
    {
        
        public string? CustName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public int? CustomerTypeId { get; set; }

        public DateTime CreateDate { get; set; }= DateTime.Now;
        public int? CreatedById { get; set; }
    }
}
