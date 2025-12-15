using AutoMapper;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Interfaces;
using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class CustomerService(ICustomerRepository repository,IMapper mapper) : ICustomerService
    {
        private readonly ICustomerRepository repository = repository;
        private readonly IMapper mapper = mapper;

        public async Task<CustomerDto> CreateCustomer(CreateCustomerDto createCustomerDto)
        {
            var Cust = mapper.Map<Customer>(createCustomerDto);
            Cust.CreateDate = DateTime.Now;
            await repository.CreateAsync(Cust);
            await repository.SaveChangeAsync();

          

            return mapper.Map<CustomerDto>(Cust);
        }

        public async Task<bool> DeleteCustomer(int customerId)
        {
           var Cust=await repository.GetByIdAsync(customerId);
            if(Cust == null) return false;
            await repository.DeleteAsync(Cust);
            await repository.SaveChangeAsync();
            return true;
        }

        public async Task<IEnumerable<CustomerDto>> GetAllCustomers()
        {
            var getdata = await repository.GetAllAsync();
            return mapper.Map<IEnumerable<CustomerDto>>(getdata);

        }

        public async Task<CustomerDto?> GetCustomerById(int id)
        {
           var getid=await repository.GetByIdAsync(id);
            if (getid == null) return null;
            return mapper.Map<CustomerDto>(getid);
        }

        public async Task<bool> UpdateCustomer(int id, CreateCustomerDto updateCustomerDto)
        {
           var cust=await repository.GetByIdAsync(id);
            if (cust == null) return false;
            mapper.Map(updateCustomerDto, cust);
            await repository.UpdateAsync(cust);
            await repository.SaveChangeAsync();
            return true;
        
        }
    }
}
