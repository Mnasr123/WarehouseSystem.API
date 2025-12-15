using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Infrastructure.Repositories;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService service) : ControllerBase
    {
        private readonly ICategoryService service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll(int id)
        {
            if (id<=0)
            { 
               return Ok(await service.GetAllAsync());
            }
            else
            {
              return  Ok(await service.GetByIdAsync(id));
            
            }
        }

        [HttpPut]   
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CreateCategoryDto dto)
        {
            return await service.UpdateAsync(id, dto)==true? Ok("Updated"):NotFound();

        }

        [HttpPost]

        public async Task<IActionResult> CreatCategory([FromBody] CreateCategoryDto dto)
        {
            var add= await service.CreateAsync(dto);
            return Ok(add);

        }


        [HttpDelete]

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category=await service.DeleteAsync(id);

            return Ok("Deleted");


        }
    }
}
