using WarehouseSystem.Application.DTOS;

namespace WarehouseSystem.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto> CreateCustomer(CreateCustomerDto createCustomerDto);

        Task<bool> UpdateCustomer(int id,CreateCustomerDto updateCustomerDto);

        Task<bool> DeleteCustomer (int customerId);

        Task<CustomerDto?> GetCustomerById(int id);

        Task<IEnumerable<CustomerDto>> GetAllCustomers();
    }
}
