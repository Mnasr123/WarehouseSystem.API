using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;

namespace WarehouseSystem.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController(IMapper mapper, AppDbContext dbContext) : ControllerBase
    {
        private readonly IMapper mapper = mapper;
        private readonly AppDbContext dbContext = dbContext;

        [HttpPost]
        public async Task<IActionResult> Create(CreateSupplierDTO supplierDTO)
        {
if(string.IsNullOrEmpty(supplierDTO.Name)) return BadRequest(new { message = "Supplier name is required." });

var checksupplier=await dbContext.Set<Supplier>().AnyAsync(a=>a.Name==supplierDTO.Name);
            if(checksupplier) return BadRequest(new { message = "Supplier already exists." });

            var addsupplier = new Supplier();

            mapper.Map(supplierDTO, addsupplier);

            dbContext.Set<Supplier>().Add(addsupplier);
            await dbContext.SaveChangesAsync();
            return Ok(new { message = "Supplier created successfully", supplierId = addsupplier.Id });
        }
        [HttpPut]

        public async Task<IActionResult> UpdateSupplier(int id,CreateSupplierDTO dTO)
        {
            if (string.IsNullOrEmpty(dTO.Name)) return BadRequest(new { message = "Supplier name is required." });

            var checksupplier = await dbContext.Set<Supplier>().AnyAsync(a => a.Name == dTO.Name&&a.Id!=id);
            if (checksupplier) return BadRequest(new { message = "Supplier already exists." });

           var Getsupplier = await dbContext.Set<Supplier>().FindAsync(id);
            if (Getsupplier == null)
                return NotFound(new { message = "Supplier not found." });
            dTO.Phone=dTO.Phone ?? Getsupplier.Phone;
            mapper.Map(dTO, Getsupplier);
           
            dbContext.Set<Supplier>().Update(Getsupplier);
            await dbContext.SaveChangesAsync();
            return Ok(new { message = "Supplier updated successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetSupplier()
        {
            var checksupplier =await dbContext.Set<Supplier>().ToListAsync();

            return Ok(new { checksupplier });
        }
        [HttpDelete]

        public async Task<IActionResult> Deletesupplier(int id)
        {
            var checksupplier = await dbContext.Set<Supplier>().FindAsync(id);
            if (checksupplier == null) return NotFound();

            dbContext.Set<Supplier>().Remove(checksupplier);
            await dbContext.SaveChangesAsync();
            return Ok("Supplier deleted successfully.");

        }
    }
}
