namespace WarehouseSystem.Application.DTOS
{
    public class CreateBatchWarehouseDto
    {

        public int WarehouseId { get; set; }
        public int ItemId { get; set; }

        public decimal AddingStock { get; set; }
        public decimal Stock { get; set; }

        public decimal CostPrice { get; set; }
        public DateTime DateCreate { get; set; }=DateTime.Now;
        public int UserCreateId { get; set; }
    }
}
