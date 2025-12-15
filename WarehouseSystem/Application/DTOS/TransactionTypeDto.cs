namespace WarehouseSystem.Application.DTOS
{
    public class TransactionTypeDto
    {
        public int Id { get; set; }
        public string? TransactionTypeName { get; set; } 

        public string? CreatebyUser { get; set; }

        public DateTime Date { get; set; }
    }
}
