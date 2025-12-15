using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesInvoicesController(ISalesInvoiceService service,IBatchWarehouseService batch) : ControllerBase
    {
        private readonly ISalesInvoiceService service = service;
        private readonly IBatchWarehouseService batch = batch;

        [HttpPost]
        public async Task<IActionResult> AddSalesInvoice(CreateSalesInvoiceDto createSalesInvoiceDto)
        {
            var saleadd = await service.CreateAsync(createSalesInvoiceDto);
            await service.GetIdAsync(saleadd.Id);
            //نخصم من الرصيد(BatchWarehouses)وسعر البيع من الايتم وتضاف فى جدول الحركات ةتفاصيله
            return Ok(await service.GetIdAsync(saleadd.Id));

        }
        [HttpDelete]
        public async Task<IActionResult> DeleteSaleInv(int id)
        {
            var check = await service.DeleteAsync(id);
            if (check == false) return BadRequest("Not Found!");
            return Ok("Deleted");
        }


        [HttpGet]
        [Route("Id")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await service.GetIdAsync(id));


        }

        [HttpGet]
        public async Task<IActionResult> GetAsync()
        {
            return Ok(await service.GetAsync());


        }

        [HttpPut]
        public async Task<IActionResult> UpdateSale(int id,CreateSalesInvoiceDto createSalesInvoiceDto)
        {


           return await service.UpdateAsync(createSalesInvoiceDto, id) ? Ok("Updated") : NotFound();

        }
    }
}
