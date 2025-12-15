using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class SalesInvoiceDto
    {
        public int Id { get; set; }
        public string? InvoiceNo { get; set; }
        public string? User { get; set; }
        public string? Customer { get; set; }
        public DateTime CreatedDate { get; set; }

        public decimal Total { get; set; }
        public decimal Disc { get; set; }

        public decimal Tax { get; set; }

        public decimal Net { get; set; }
        public List<SalesInvoiceItemDto>? SalesInvoiceItemDtos { get; set; } = new();
    }
}
