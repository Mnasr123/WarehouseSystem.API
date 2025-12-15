using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController(ICustomerService  Service) : ControllerBase
    {
        private readonly ICustomerService customerSevice = Service;

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CreateCustomerDto  dto)
        {
          var Customer= await Service.CreateCustomer(dto);
          return Ok( await Service.GetCustomerById(Customer.Id));

        

        }
        [HttpDelete]

        public async Task<IActionResult> DeleteCustomer(int id)
        {
          
          var Custid= await Service.DeleteCustomer(id);
            if (Custid == false) return NotFound();
            return Ok("Deleted");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCustomer(int id,CreateCustomerDto dto)
        {
           var checkCust= await Service.UpdateCustomer(id, dto);
            return checkCust == false ?  NotFound(): Ok("Updated");
           



        }
        [HttpGet("id")]

        public async Task<IActionResult> GetBatchbyId(int id)
        {
      
            return Ok(await Service.GetCustomerById(id));
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {

           
            return Ok(await Service.GetAllCustomers());
        }

    }
}
