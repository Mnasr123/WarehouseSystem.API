using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Transactions;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionTypesController(ITransactionTypeSevice sevice) : ControllerBase
    {
        private readonly ITransactionTypeSevice sevice = sevice;

        [HttpPost]

        public async Task<IActionResult> CreateAsync([FromBody] TransactionTypeCreateDto dto)
        {
            var data = await sevice.CreateAsync(dto);
            return Ok(data);

        }
        [HttpDelete]

        public async Task<IActionResult> DeleteAsync(int id)
        {

            await sevice.DeleteAsync(id);
            return Ok("Deleted");

        }
        [HttpPut]
        public async Task<IActionResult> UpdateAsync(int id, TransactionTypeCreateDto dto)
        {
            return await sevice.UpdateAsync(id, dto) == true ? Ok("Updated") : NotFound();

        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int id)
        {
            if (id <= 0)
            {
                return Ok(await sevice.GetAllAsync());
            }
            else
            {
                return Ok(await sevice.GetByIdAsync(id));

            }
        }
    }
}
