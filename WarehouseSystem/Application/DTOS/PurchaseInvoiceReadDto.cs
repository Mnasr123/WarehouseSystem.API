using System.ComponentModel.DataAnnotations.Schema;
using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Application.DTOS
{
    public class PurchaseInvoiceReadDto
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string? Supplier { get; set; }
        public DateTime Date { get; set; }
        public string? Warehouse { get; set; }
        public decimal TotalAmount { get; set; }
        public string? CreatedByUser { get; set; }
        public List<PurchaseInvoiceItemReadDto> purchaseInvoiceItems { get; set; } = new();
   
    }
}
