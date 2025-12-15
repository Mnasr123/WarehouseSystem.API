namespace WarehouseSystem.Domain.Entities
{
    public class CustomerType
    {
        public int Id { get; set; }
        public string? CustType { get; set; }

        public DateTime CreateDate { get; set; }
        public int? CreatedById { get; set; }
        public string? Image { get; set; }
        public User? CreatedBy { get; set; }
    }
}
