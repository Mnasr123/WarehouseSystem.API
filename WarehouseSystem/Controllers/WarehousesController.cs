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
    public class WarehousesController(IMapper mapper,AppDbContext dbContext) : ControllerBase
    {
        private readonly IMapper mapper = mapper;
        private readonly AppDbContext dbContext = dbContext;

        [HttpPost]
        public async Task<IActionResult> CreateWarehouse(WarehouseDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name)||dto.WarehouseTypeId<=0)
                return BadRequest("Name and WarehouseType is required");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
          ?? User.FindFirst("sub")?.Value
          ?? User.FindFirst("user_id")?.Value;
            
            var warehose= mapper.Map<Warehouse>(dto);
            warehose.CreateByUserId=userId==null?2:int.Parse(userId);
            dbContext.Set<Warehouse>().Add(warehose);
           await dbContext.SaveChangesAsync();

            var warehouseDto = await dbContext.Set<Warehouse>()
                  .Where(w => w.Id == warehose.Id)
                  .ProjectTo<WarehouseReadDto>(mapper.ConfigurationProvider)
                  .FirstOrDefaultAsync();

            return Ok(warehouseDto);

            


        }

        [HttpGet] 
        public async Task<IActionResult> Get(int? id)
        {
            if (id != null)
            {
                var Get = await dbContext.Set<Warehouse>().Include(i => i.WarehouseType).Include(i => i.CreateByUser).SingleOrDefaultAsync(a=>a.Id==id);

                var result = mapper.Map<WarehouseReadDto>(Get);
            return Ok(result);
            }
            else
            {
                var Get = await dbContext.Set<Warehouse>().Include(i => i.WarehouseType).Include(i => i.CreateByUser).ToListAsync();
                var result = mapper.Map<List<WarehouseReadDto>>(Get);
                return Ok(result);
            }

            
           
        }
        [HttpPut]
        public async Task<IActionResult> UpdateWarehouse(int id,WarehouseDto dto)
        {
            if (string.IsNullOrEmpty(dto.Name) || dto.WarehouseTypeId <= 0)
                return BadRequest("Name and WarehouseType is required");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
          ?? User.FindFirst("sub")?.Value
          ?? User.FindFirst("user_id")?.Value;

            var check=await dbContext.Set<Warehouse>().SingleOrDefaultAsync(a=>a.Id==id);
            if (check != null)
            {
                var warehose = mapper.Map<Warehouse>(dto);
                warehose.CreateByUserId = userId == null ? 2 : int.Parse(userId);
                dbContext.Set<Warehouse>().Update(warehose);
               await dbContext.SaveChangesAsync();
                return Ok(check) ;
            }
            return NotFound();  
          


        }


    }
}
