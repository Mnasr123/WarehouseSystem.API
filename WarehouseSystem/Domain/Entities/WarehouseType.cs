namespace WarehouseSystem.Domain.Entities
{
    public class WarehouseType
    {
        public int Id { get; set; }
        public string WarehouseTypeName { get; set; } = string.Empty;
     
        public int CreatebyUserId { get; set; }

        public DateTime Date { get; set; }= DateTime.Now;

        public User? CreatebyUser { get; set; }
    }
}
