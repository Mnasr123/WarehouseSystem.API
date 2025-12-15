using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class CreateCustomerTypeDto
    {
        public int? Id { get; set; }
        public string? CustType { get; set; }

        public DateTime CreateDate { get; set; }
        public int CreatedById { get; set; }

        public string? Image { get; set; }
         
    }
}
