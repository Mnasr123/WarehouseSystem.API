using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
   
    public class ItemsController(AppDbContext dbContext,IMapper mapper) : ControllerBase
    {
        private readonly AppDbContext dbContext = dbContext;
        private readonly IMapper mapper = mapper;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ItemDTO item)
        {
            if(string.IsNullOrEmpty(item.Code) || string.IsNullOrEmpty(item.Name)|| item.CategoryId <= 0)
                return BadRequest(new { message = "Name , Code and CategoryId are required." });

            var ckeckitem = await dbContext.Set<Item>().AnyAsync(a => a.Name == item.Name||a.Code==item.Code);
            if (ckeckitem) return BadRequest(new { message = "Item Name and code Must Unique." });


            var additem = new Item();

            item.CreatedAt = DateTime.UtcNow;
            
            mapper.Map(item, additem);
            dbContext.Set<Item>().Add(additem);
            await dbContext.SaveChangesAsync();
            return Ok(new { message = "Item created", itemId = additem.Id });

        }

        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            var items = await dbContext.Set<Item>()
       .Include(i => i.Category)
       .Include(i => i.UpdatedByUser)
       .ToListAsync();

            return Ok(mapper.Map<IEnumerable<GetItemDto>>(items));
        }

        [HttpGet]
        [Route("id")]
        public async Task<IActionResult> GetById(int id)
        {
            var Getitem = await dbContext.Set<Item>().Include(i => i.Category).Include(i => i.UpdatedByUser)
         .ProjectTo<GetItemDto>(mapper.ConfigurationProvider).SingleOrDefaultAsync(a=>a.Id==id);
           
            return Ok(mapper.Map<GetItemDto>(Getitem));

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteitem(int id)
        {
            var GetItem = await dbContext.Set<Item>().FindAsync(id);
            if (GetItem == null) return NotFound();

            
            dbContext.Set<Item>().Remove(GetItem);
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Item deleted" });

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(UpdateItemdto _itemDTO,int id)
        {
            if(string.IsNullOrEmpty(_itemDTO.Name)&&_itemDTO.CategoryId<=0)
                return BadRequest(new { message = "Name and CategoryId are required." });

            var ckeckitem = await dbContext.Set<Item>().AnyAsync(a => (a.Name == _itemDTO.Name || a.Code == _itemDTO.Code)&&a.Id!=id);
            if (ckeckitem) return BadRequest(new { message = "Item Name and code Must Unique." });

            var GetItem=await dbContext.Set<Item>().FindAsync(id);
            if (GetItem == null) return NotFound();
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
             ?? User.FindFirst("sub")?.Value
             ?? User.FindFirst("user_id")?.Value;
            _itemDTO.UpdatedByUserId =userId==null?2: int.Parse(userId);
            _itemDTO.UpdatedAt = DateTime.UtcNow;
            mapper.Map(_itemDTO,GetItem);

            dbContext.Set<Item>().Update(GetItem);
            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Item updated successfully." });
        }
    }
}
