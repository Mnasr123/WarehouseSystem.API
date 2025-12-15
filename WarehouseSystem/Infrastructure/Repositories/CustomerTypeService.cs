using AutoMapper;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class CustomerTypeService(ICustomerTypeReporistory reporistory,IMapper mapper, IHttpContextAccessor httpContextAccessor) : ICustomerTypeService
    {
        private readonly ICustomerTypeReporistory reporistory = reporistory;
        private readonly IMapper mapper = mapper;
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor;

        public async Task<int> AddAsync(CreateCustomerTypeDto dto)
        {
            var user = httpContextAccessor.HttpContext?.User;
            var userId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? user?.FindFirst("sub")?.Value
                ?? user?.FindFirst("user_id")?.Value;
             

            var cust= mapper.Map<CustomerType>(dto);
            cust.CreatedById = userId == null ? 2 : int.Parse(userId);
            await reporistory.AddTypeAsync(cust);
            await reporistory.SaveChangeAsync();
            return cust.Id;   
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var check= await  reporistory.GetTypeByIdAsync(id);
            await reporistory.DeleteTypeAsync(check);
            await reporistory.SaveChangeAsync();
            return true;

        }

        public async Task<CreateCustomerTypeDto> GetTypeid(int id)
        {
              var check = await reporistory.GetTypeByIdAsync(id);
            return mapper.Map<CreateCustomerTypeDto>(check);
           
           
        }
    }
}
