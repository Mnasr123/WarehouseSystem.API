using AutoMapper;
using WarehouseSystem.Application.DTOS;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Interfaces;

namespace WarehouseSystem.Infrastructure.Repositories
{
    public class TransactionTypeSevice(IMapper mapper,ITransactionTypeRepository repository) : ITransactionTypeSevice
    {
        private readonly IMapper mapper = mapper;
        private readonly ITransactionTypeRepository repository = repository;

        public async Task<TransactionTypeDto> CreateAsync(TransactionTypeCreateDto transactionTypeCreateDto)
        {

        
            var create=mapper.Map<TransactionType>(transactionTypeCreateDto);
            await repository.AddAsync(create);
            await repository.SaveChangesAsync();
            return mapper.Map<TransactionTypeDto>(create);
        }

        public async Task<bool> DeleteAsync(int id)
        {

          var Type=  await repository.GetByIdAsync(id);
            if (Type == null) return false;
           await repository.DeleteAsync(Type);
            await repository.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TransactionTypeDto>> GetAllAsync()
        {
           var data=await repository.GetAllAsync();
          return mapper.Map<IEnumerable<TransactionTypeDto>>(data);

        }

        public async Task<TransactionTypeDto?> GetByIdAsync(int id)
        {
        var GetById=await repository.GetByIdAsync(id);
        if(GetById==null) return null;
            return mapper.Map<TransactionTypeDto>(GetById);
        }

        public async Task<bool> UpdateAsync(int id, TransactionTypeCreateDto transactionTypeCreateDto)
        {
             var transtype=await repository.GetByIdAsync(id);
            if (transtype == null) return false;
 
            mapper.Map(transactionTypeCreateDto,transtype);
          await  repository.UpdateAsync(transtype);
            await repository.SaveChangesAsync();
            return true;

        }
    }
}
