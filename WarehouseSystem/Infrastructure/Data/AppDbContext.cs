using Microsoft.EntityFrameworkCore;
using WarehouseSystem.Domain.Entities;

namespace WarehouseSystem.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

       
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Products.db");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Supplier>().ToTable("Suppliers");
            modelBuilder.Entity<Category>().ToTable("Categories");
            modelBuilder.Entity<PurchaseInvoice>().ToTable("PurchaseInvoices");
            modelBuilder.Entity<PurchaseInvoiceItem>().ToTable("PurchaseInvoiceItems");
            modelBuilder.Entity<User>().ToTable("User");
            modelBuilder.Entity<Item>().ToTable("Items");
            modelBuilder.Entity<WarehouseType>().ToTable("WarehouseTypes");
            modelBuilder.Entity<Warehouse>().ToTable("Warehouses");
            modelBuilder.Entity<InventoryRecord>().ToTable("InventoryRecords");
            modelBuilder.Entity<InventoryRecordItem>().ToTable("InventoryRecordItems");
            modelBuilder.Entity<TransactionType>().ToTable("TransactionTypes");
            modelBuilder.Entity<BatchWarehouse>().ToTable("BatchWarehouses");
            modelBuilder.Entity<Customer>().ToTable("Customers");
            modelBuilder.Entity<CustomerType>().ToTable("CustomerTypes");
            modelBuilder.Entity<SalesInvoice>().ToTable("SalesInvoices");
            modelBuilder.Entity<SalesInvoiceItem>().ToTable("SalesInvoiceItems");

            // مثال على العلاقات (يمكنك إلغاء التعليق بعد التأكد من الخصائص)
            // modelBuilder.Entity<Item>()
            //     .HasOne(i => i.UpdatedByUser)
            //     .WithMany()
            //     .HasForeignKey(i => i.UpdatedByUserId);

            // modelBuilder.Entity<Item>()
            //     .HasOne(i => i.category)
            //     .WithMany()
            //     .HasForeignKey(i => i.CategoryId);

            // modelBuilder.Entity<PurchaseInvoice>()
            //     .HasOne(i => i.user)
            //     .WithMany()
            //     .HasForeignKey(i => i.CreatedByUserId);
        }
    }
}
