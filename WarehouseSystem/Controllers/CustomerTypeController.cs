using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerTypeController(ICustomerTypeService _service) : ControllerBase
    {
      
        private readonly ICustomerTypeService service = _service;
        public class UploadFileRequest
        {
            public IFormFile File { get; set; }
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerTypeDto createCustomerTypeDto)
        {
           var cust=  await service.AddAsync(createCustomerTypeDto);
             
            return Ok(await service.GetTypeid(cust));


        }
        [HttpPost]
        [Route("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] UploadFileRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("File is empty");

            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            //var fileName = Guid.NewGuid() + Path.GetExtension(request.File.FileName);
            var fileName =  request.File.FileName;
            var filePath = Path.Combine(uploadsPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await request.File.CopyToAsync(stream);

            return Ok(fileName);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteType(int id)
        {
           await service.DeleteAsync(id);
            return Ok();
        }
    }



}
