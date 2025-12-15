using AutoMapper;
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
    public class WarehouseTypesController(IMapper mapper,AppDbContext dbContext) : ControllerBase
    {
        private readonly IMapper mapper = mapper;
        private readonly AppDbContext dbContext = dbContext;

        [HttpPost]
        public async Task<IActionResult> CreateWarehouseType(WarehouseTypeDto typeDto)
        {
            if (string.IsNullOrEmpty(typeDto.WarehouseTypeName))
                return BadRequest("Name Is Require");
            
        var type=mapper.Map<WarehouseType>(typeDto);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? User.FindFirst("sub")?.Value
                    ?? User.FindFirst("user_id")?.Value;
            type.CreatebyUserId= userId==null?2:int.Parse(userId);
            dbContext.Set<WarehouseType>().Add(type);
            await dbContext.SaveChangesAsync();


            return Ok(typeDto);

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var types = await dbContext.Set<WarehouseType>()
                .Select(x => new WarehouseTypeDtoExtended
                {
                    Id = x.Id,
                    WarehouseTypeName = x.WarehouseTypeName,
                    Date = x.Date
                }).ToListAsync();
            return Ok(types);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var type = await dbContext.Set<WarehouseType>().FindAsync(id);
            if (type == null) return NotFound();

            dbContext.Set<WarehouseType>().Remove(type);
            await dbContext.SaveChangesAsync();
            return NoContent();
        }


    }
}
