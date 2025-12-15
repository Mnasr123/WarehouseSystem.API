using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BatchWarehousesController(IBatchWarehouseService service) : ControllerBase
    {
        private readonly IBatchWarehouseService service = service;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var data = await service.GetAsync();
            return Ok(data);
        }
        [HttpGet("id")]
    
        public async Task<IActionResult> GetBatchbyId(int id)
        {
            var batchbyId = await service.GetByIdAsync(id);
            return Ok(batchbyId);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var Id = await service.DeleteAsync(id);
            if (Id == false) return NotFound();
            else
                return Ok("Deleted");

        }
        [HttpPost]
        public async Task<IActionResult> Createbatch(CreateBatchWarehouseDto dto)
        {

            var AddBatch = await service.CreateAsync(dto);
            return Ok(await service.GetByIdAsync(AddBatch.Id));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateBatch(int id, CreateBatchWarehouseDto dto)
        {
         
            return await service.UpdateAsync(id, dto)==true? Ok("Updated"): NotFound();

        }
    }
}
