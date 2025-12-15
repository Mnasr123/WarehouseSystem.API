using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class SalesInvoiceService(IMapper mapper, ISalesInvoiceRepositry repositry, IHttpContextAccessor httpContextAccessor) : ISalesInvoiceService
    {
        private readonly IMapper mapper = mapper;
        private readonly ISalesInvoiceRepositry repositry = repositry;
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

        public async Task<SalesInvoiceDto> CreateAsync(CreateSalesInvoiceDto createSalesInvoiceDto)
        {

            var user = httpContextAccessor.HttpContext?.User;

            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value
                ?? user?.FindFirst("user_id")?.Value;

            var addsales = mapper.Map<SalesInvoice>(createSalesInvoiceDto);
            addsales.InvoiceNo =await repositry.GenerateInvoiceNumber();
            addsales.UserId = userId == null ? 2 : int.Parse(userId);
            addsales.Net = addsales.Total - (addsales.Total * addsales.Disc / 100) + addsales.Tax;

            addsales.SalesInvoiceItems = mapper.Map<List<SalesInvoiceItem>>(createSalesInvoiceDto.CreateSalesInvoiceItemDtos);
            await repositry.CreateAsync(addsales);

            await repositry.SaveChangeAsync();

            return mapper.Map<SalesInvoiceDto>(addsales);
        }
        
        public async Task<bool> DeleteAsync(int id)
        {
            var Saleid = await repositry.GetByIdAsync(id);
            if (Saleid == null) return false;

            await repositry.DeleteAsync(Saleid);
            await repositry.SaveChangeAsync();
            return true;
        }

        public async Task<IEnumerable<SalesInvoiceDto>> GetAsync()
        {
            var Data = await repositry.GetAsync();
            return mapper.Map<IEnumerable<SalesInvoiceDto>>(Data);
        }

        public async Task<SalesInvoiceDto> GetIdAsync(int id)
        {
            var SalesId = await repositry.GetByIdAsync(id);

            return mapper.Map<SalesInvoiceDto>(SalesId);
        }

        public async Task<bool> UpdateAsync(CreateSalesInvoiceDto updateSalesInvoiceDto, int id)
        {
            var saleid = await repositry.GetByIdAsync(id);
            if (saleid == null) return false;
            var SaleMap = mapper.Map(updateSalesInvoiceDto, saleid);
 
            SaleMap.SalesInvoiceItems = mapper.Map<List<SalesInvoiceItem>>(updateSalesInvoiceDto.CreateSalesInvoiceItemDtos);
            await repositry.UpdateAsync(SaleMap);
            await repositry.SaveChangeAsync();
            return true;


        }

    }
}
