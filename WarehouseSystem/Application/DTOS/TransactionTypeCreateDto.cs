namespace WarehouseSystem.Application.DTOS
{
    public class TransactionTypeCreateDto
    {
         
        public string TransactionTypeName { get; set; } = string.Empty;

        public DateTime Date { get; set; }= DateTime.UtcNow;
    }
}
