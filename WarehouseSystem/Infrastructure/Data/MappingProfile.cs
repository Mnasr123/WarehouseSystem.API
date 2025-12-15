using AutoMapper;
using WarehouseSystem.Domain.Entities;
using WarehouseSystem.Application.DTOS;

namespace WarehouseSystem.Infrastructure.Data
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {

            CreateMap<CreateSupplierDTO, Supplier>();

            /////////items
            CreateMap<ItemDTO, Item>();

            CreateMap<Item, GetItemDto>()
            .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.UpdatedByUser, opt => opt.MapFrom(src => src.UpdatedByUser.Username));

            CreateMap<UpdateItemdto, Item>();
            //////////////////////

            ///////////Category
            CreateMap<CreateCategoryDto, Category>();
            CreateMap<CategoryDto, Category>().ReverseMap();

            //////////////

            //////////////////

            CreateMap<TransactionType, TransactionTypeDto>()
                .ForMember(dest => dest.CreatebyUser, opt => opt.MapFrom(src => src.CreatebyUser.Username));

            CreateMap<TransactionTypeCreateDto, TransactionType>();


            ////////////////

            ///////////PurchaseInvoice
            CreateMap<PurchaseInvoiceDto, PurchaseInvoice>();

            CreateMap<PurchaseInvoice, PurchaseInvoiceReadDto>()
           .ForMember(dest => dest.Supplier, opt => opt.MapFrom(src => src.Supplier.Name))
        .ForMember(dest => dest.CreatedByUser, opt => opt.MapFrom(src => src.CreatedByUser.Username))
       .ForMember(dest => dest.purchaseInvoiceItems, opt => opt.MapFrom(src => src.PurchaseInvoiceItems))
                 .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.Warehouse.Name));

            ////////////////////


            ///////////PurchaseInvoiceItem
            CreateMap<PurchaseInvoiceDto, PurchaseInvoiceItem>();

            CreateMap<PurchaseInvoiceItem, PurchaseInvoiceItemReadDto>()
             .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item.Name))
    .ForMember(dest => dest.PurchaseInvoice, opt => opt.MapFrom(src => src.PurchaseInvoice.Id));
            /////////////


            /////////////WarehouseType
            CreateMap<WarehouseTypeDto, WarehouseType>();
            CreateMap<WarehouseType, WarehouseTypeDtoExtended>().ReverseMap();
            ///////////

            ////////////Warehouse
            CreateMap<WarehouseDto, Warehouse>();

            CreateMap<Warehouse, WarehouseReadDto>()
                .ForMember(dest => dest.CreateByUser, opt => opt.MapFrom(src => src.CreateByUser.Username))
    .ForMember(dest => dest.WarehouseType, opt => opt.MapFrom(src => src.WarehouseType.WarehouseTypeName));
            //////////////



            /////////InventoryRecord

            CreateMap<InventoryRecordDto, InventoryRecord>();
            CreateMap<InventoryRecord, InventoryRecordReadDto>()
                .ForMember(dest => dest.CreateByUser, opt => opt.MapFrom(src => src.CreateByUser.Username))
    .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.Warehouse.Name))
            .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => src.TransactionType.TransactionTypeName))
             .ForMember(dest => dest.InventoryRecordItemReadDtos, opt => opt.MapFrom(src => src.InventoryRecordItems));

            /////////////////////

            /////////InventoryRecordItem

            CreateMap<InventoryRecordItem, InventoryRecordItemReadDto>()
                .ForMember(dest => dest.InventoryRecord, opt => opt.MapFrom(src => src.InventoryRecord.Id))
    .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item.Name));

            ///////////////////////

            /////////////BatchWarehouse

            CreateMap<CreateBatchWarehouseDto, BatchWarehouse>();
            CreateMap<BatchWarehouse, BatchWarehouseDto>()
                .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item != null ? src.Item.Name : null))
            .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.Name : null))
            .ForMember(dest => dest.UserCreate, opt => opt.MapFrom(src => src.UserCreate != null ? src.UserCreate.Username : null));

            ////////////////////Customer
            CreateMap<CreateCustomerDto, Customer>();
            CreateMap<Customer, CustomerDto>()
                  .ForMember(dest => dest.CustomerType, opt => opt.MapFrom(src => src.CustomerType != null ? src.CustomerType.CustType : null))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy != null ? src.CreatedBy.Username : null));

            /////////////////////////


            ///////SalesInvoice
            CreateMap<CreateSalesInvoiceDto, SalesInvoice>();
            CreateMap<SalesInvoice, SalesInvoiceDto>()
                  .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User != null ? src.User.Username : null))
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer != null ? src.Customer.CustName : null))
                   .ForMember(dest => dest.SalesInvoiceItemDtos, opt => opt.MapFrom(src => src.SalesInvoiceItems));
            //////////

            //////////SalesInvoiceItem

            CreateMap<CreateSalesInvoiceItemDto, SalesInvoiceItem>();
            CreateMap<SalesInvoiceItem, SalesInvoiceItemDto>()
                 .ForMember(dest => dest.Warehouse, opt => opt.MapFrom(src => src.Warehouse != null ? src.Warehouse.Name : null))
                .ForMember(dest => dest.Item, opt => opt.MapFrom(src => src.Item != null ? src.Item.Name : null))
                .ForMember(dest => dest.SalesInvoice, opt => opt.MapFrom(src => src.SalesInvoice != null ? src.SalesInvoice.InvoiceNo : null));

            ////////////////////CustomerType
            CreateMap<CreateCustomerTypeDto, CustomerType>().ReverseMap();
            
        }
    }
}
