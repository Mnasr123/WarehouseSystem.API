using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryRecordsController(IMapper mapper ,AppDbContext dbContext) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AddTransaction(InventoryRecordDto dto)
        {
            if (dto.Items == null || !dto.Items.Any())
                return BadRequest("No items provided in the transaction.");
            foreach (var invrec in dto.Items)
            {
                var checkitem = await dbContext.Set<Item>().AnyAsync(i => i.Id == invrec.ItemId);
                if (!checkitem)
                    return BadRequest($"Item with ID {invrec.ItemId} not found.");
            }

            if (dto.TransactionTypeId <= 0 || dto.WarehouseId <= 0)
                return BadRequest("Type And Warehouse Required");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
          ?? User.FindFirst("sub")?.Value
          ?? User.FindFirst("user_id")?.Value;

            // بدء معاملة (Transaction)
            await using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                // إنشاء السجل الرئيسي (InventoryRecord)
                var result =mapper.Map<InventoryRecord>(dto);
            result.CreateByUserId=userId==null?2:int.Parse(userId);
            result.InventoryNo = await GenerateInvoiceNumber();
            result.Date= DateTime.Now;

            dbContext.Set<InventoryRecord>().Add(result);
            await dbContext.SaveChangesAsync();

                // إنشاء العناصر الفرعية (InventoryRecordItems)
                var recordItems = dto.Items.Select(item => new InventoryRecordItem
                {
                    InventoryRecordId = result.Id,
                    ItemId = item.ItemId,
                    BatchNo = item.BatchNo,
                    CostPrice = item.CostPrice,
                    Quantity = item.Quantity,
                    Price = item.Price
                }).ToList();

                dbContext.Set<InventoryRecordItem>().AddRange(recordItems);
                await dbContext.SaveChangesAsync();

                // تأكيد المعاملة (Commit)
                await transaction.CommitAsync();


                /////////////////View Data

                var Record = await dbContext.Set<InventoryRecord>()
                  .Where(w => w.Id == result.Id)
                  .ProjectTo<InventoryRecordReadDto>(mapper.ConfigurationProvider)
                  .FirstOrDefaultAsync();

            return Ok(Record);
            }
            catch (Exception ex)
            {
                // في حالة الخطأ: التراجع عن كل العمليات (Rollback)
                await transaction.RollbackAsync();
                return StatusCode(500, $"Transaction failed: {ex.Message}");
            }
        }

        // ✅ Helper method لتوليد رقم الباتش
        //private async Task<string> GenerateBatchNumber()
        //{
        //    var year = DateTime.UtcNow.Year;
        //    var count = await dbContext.Set<InventoryRecordItem>().CountAsync(i => i.Date.Year == year);
        //    var number = count + 1;

        //    return $"Mov-{year}{number:D4}";
        //}

        // ✅ Helper method لتوليد رقم الفاتورة
        private async Task<string> GenerateInvoiceNumber()
        {
            var year = DateTime.UtcNow.Year;
            var count = await dbContext.Set<InventoryRecord>().CountAsync(i => i.Date.Year == year);
            var number = count + 1;

            return $"Mov-{year}{number:D4}";
        }

        [HttpGet]

        public async Task<IActionResult> GetData(int? id)
        {

           if(id == null)
            {
                var Record = await dbContext.Set<InventoryRecord>()
                    .ProjectTo<InventoryRecordReadDto>(mapper.ConfigurationProvider)
                    .ToListAsync();
                return Ok(Record);
            }
           else
            {
                var Record = await dbContext.Set<InventoryRecord>().Where(a=>a.Id==id)
               .ProjectTo<InventoryRecordReadDto>(mapper.ConfigurationProvider)
               .SingleOrDefaultAsync();

                if (Record == null)
                    return NotFound();

                return Ok(Record);

            }



        }
    }
}
