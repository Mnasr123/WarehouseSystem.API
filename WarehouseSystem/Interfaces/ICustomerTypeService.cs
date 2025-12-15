using WarehouseSystem.Application.DTOS;

namespace WarehouseSystem.Interfaces
{
    public interface ICustomerTypeService
    {
        Task<int> AddAsync(CreateCustomerTypeDto dto);
        Task<bool>  DeleteAsync(int id);

        Task<CreateCustomerTypeDto>   GetTypeid(int id);

    }
}
