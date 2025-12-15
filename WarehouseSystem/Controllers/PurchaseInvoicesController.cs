using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Infrastructure.Repositories;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseInvoicesController(AppDbContext _context, IMapper mapper,IBatchWarehouseService batch) : ControllerBase
    {
        private readonly DbContext appContext = _context;
        private readonly IMapper mapper = mapper;
        private readonly IBatchWarehouseService batch = batch;
        

      
        [HttpPost]
        public async Task<IActionResult>  CreateInvoices([FromBody] PurchaseInvoiceDto purchaseInvoiceDto)
        {

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
           ?? User.FindFirst("sub")?.Value
           ?? User.FindFirst("user_id")?.Value;
            // 2. التحقق من الأصناف
            foreach (var item in purchaseInvoiceDto.Items)
            {
                var exists = await _context.Set<Item>().AnyAsync(i => i.Id == item.ItemId);
                if (!exists)
                    return BadRequest($"Item with ID {item.ItemId} not found Please add Item First.");
                
              
            }
            var purchase = new PurchaseInvoice();
             
             
            mapper.Map(purchaseInvoiceDto, purchase);
            purchase.CreatedByUserId = userId == null ? 2 : int.Parse(userId);
            purchase.InvoiceNumber = await GenerateInvoiceNumber();
            _context.Set<PurchaseInvoice>().Add(purchase);
            await _context.SaveChangesAsync();
            /////////////////////
            ///Items

            var PurchaseItem = new PurchaseInvoiceItem();
            foreach (var item in purchaseInvoiceDto.Items)
            {
                  PurchaseItem = new PurchaseInvoiceItem();
                PurchaseItem.PurchaseInvoiceId = purchase.Id;
                PurchaseItem.ItemId = item.ItemId;
                PurchaseItem.Quantity = item.Quantity;
                PurchaseItem.UnitPrice = item.UnitPrice;
                mapper.Map(purchaseInvoiceDto, PurchaseItem);
                _context.Set<PurchaseInvoiceItem>().Add(PurchaseItem);
                await _context.SaveChangesAsync();

                var dto = new CreateBatchWarehouseDto { 
                
                AddingStock = item.Quantity,
                CostPrice= item.UnitPrice,
                DateCreate= DateTime.Now,
                ItemId= item.ItemId,
                Stock= item.Quantity,
                UserCreateId = userId == null ? 2 : int.Parse(userId),
                WarehouseId= purchase.WarehouseId

                };

               await batch.CreateAsync(dto);


            }
             
            return Ok(($"Invoice {purchase.InvoiceNumber} is Added"));

        }

       
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var invoices = await _context.Set<PurchaseInvoice>()
                .Include(i => i.Supplier) 
               .Include(i=>i.CreatedByUser)
               .Include(i => i.Warehouse)
               .Include(i=>i.PurchaseInvoiceItems).ThenInclude(p => p.Item)
                .ToListAsync();

            //////////عشان نطلع رسالة الخطأ التفصيلية:
            try
            {
                var result = mapper.Map<List<PurchaseInvoiceReadDto>>(invoices);
                return Ok(result);
            }
            catch (AutoMapperMappingException ex)
            {
                return BadRequest($"AutoMapper error: {ex.Message}\nInner: {ex.InnerException?.Message}");
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var invoice = await _context.Set<PurchaseInvoice>()
                .Include(i => i.Supplier).Include(i => i.CreatedByUser)
                .Include(i => i.PurchaseInvoiceItems)
                    .ThenInclude(pi => pi.Item)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (invoice == null)
                return NotFound();

            var result = mapper.Map<PurchaseInvoiceReadDto>(invoice);
            return Ok(result);
        }

        

  
        private async Task<string> GenerateInvoiceNumber()
        {
            var year = DateTime.UtcNow.Year;
            var count = await _context.Set<PurchaseInvoice>().CountAsync(i => i.Date.Year == year);
            var number = count + 1;

            return $"PUR-{year}{number:D4}";
        }
    }
}
