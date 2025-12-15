using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Infrastructure.Data;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class CategoryService(ICategoryRepository repository,IMapper mapper) : ICategoryService
    {
 
        private readonly ICategoryRepository repository = repository;
        private readonly IMapper mapper = mapper;

        public   async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var category = mapper.Map<Category>(dto);
            await repository.AddAsync(category);
            await repository.SaveChangesAsync();

            return mapper.Map<CategoryDto>(category);
        }

        public async Task<bool> DeleteAsync(int id)
        {
          var check= await repository.GetByIdAsync(id);
            if (check == null) return false;

            await repository.DeleteAsync(check);
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
           var AllCategory=await repository.GetAllAsync();
             
            return mapper.Map<IEnumerable<CategoryDto>>(AllCategory);
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var check = await repository.GetByIdAsync(id);
            if (check == null) return  null;

          
            return mapper.Map<CategoryDto>(check);

        }

        public async Task<bool> UpdateAsync(int id, CreateCategoryDto dto)
        {
            var Checkcategory = await repository.GetByIdAsync(id);
            if (Checkcategory == null) return false;

            mapper.Map(dto, Checkcategory);
            await repository.UpdateAsync(Checkcategory);
            await repository.SaveChangesAsync();
            return true;
        }
    }
}
