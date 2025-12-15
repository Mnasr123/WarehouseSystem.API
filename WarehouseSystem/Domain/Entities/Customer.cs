namespace WarehouseSystem.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string? CustName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public int? CustomerTypeId { get; set; }

        public DateTime CreateDate { get; set; }
        public int? CreatedById { get; set; }

        public User? CreatedBy { get; set; }
        public CustomerType? CustomerType { get; set; }

        //public ICollection<SalesInvoice>? SalesInvoices { get; set; }
    }
}
