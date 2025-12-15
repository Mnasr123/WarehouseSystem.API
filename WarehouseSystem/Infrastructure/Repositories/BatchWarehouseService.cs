using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class BatchWarehouseService(IMapper mapper, IBatchWarehouseRepository repository) : IBatchWarehouseService
    {
        private readonly IMapper mapper = mapper;
        private readonly IBatchWarehouseRepository repository = repository;

        public async Task<BatchWarehouseDto> CreateAsync(CreateBatchWarehouseDto createBatchWarehouseDto)
        {
          var AddBatch=  mapper.Map<BatchWarehouse>(createBatchWarehouseDto);
          await repository.AddAsync(AddBatch);
          await repository.SaveChangeAsync();

          return mapper.Map<BatchWarehouseDto>(AddBatch);
        }

        public async Task<bool> DeleteAsync(int id)
        {
          var batch=await repository.GetBatchById(id);
            if (batch == null) return false;
           await repository.DeleteAsync(batch);
            await repository.SaveChangeAsync();
            return true;

        }

        public async Task<IEnumerable<BatchWarehouseDto>> GetAsync()
        {
            var AllBatch=await repository.GetAllAsync();
           return  mapper.Map<IEnumerable<BatchWarehouseDto>>(AllBatch);
        }

        public async Task<BatchWarehouseDto?> GetByIdAsync(int id)
        {
           var BatchId=await repository.GetBatchById(id);
            if (BatchId == null) return null;
            return mapper.Map<BatchWarehouseDto>(BatchId);
        }

        public async Task<bool> UpdateAsync(int id, CreateBatchWarehouseDto createBatchWarehouseDto)
        {
            var BatchById=await repository.GetBatchById(id);
            if (BatchById == null) return false;

  var Batchwarehouse= mapper.Map(createBatchWarehouseDto, BatchById);
            await repository.UpdateAsync(Batchwarehouse);
            await repository.SaveChangeAsync();
            return true;
           
        }
    }
}
