namespace WarehouseSystem.Domain.Entities
{
    public class TransactionType
    {
        public int Id { get; set; }
        public string TransactionTypeName { get; set; } = string.Empty;

        public int CreatebyUserId { get; set; }

        public DateTime Date { get; set; }

        public User? CreatebyUser { get; set; }
    }
}
