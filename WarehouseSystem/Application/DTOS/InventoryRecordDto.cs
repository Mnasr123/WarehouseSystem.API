using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class InventoryRecordDto
    {
       

        public int WarehouseId { get; set; }
       
        public int TransactionTypeId { get; set; }
        
        public string? Notes { get; set; }


        public List<InventoryRecordItemDto>? Items { get; set; } = new();

    }
}
