using AxisERP.Models;
using AxisERP.Repositories.VoucherRepositories;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<ProductWarehouse> ProductWarehouses { get; set; }
        public DbSet<PurchaseOrderItem> purchaseOrderItems { get; set; }
        public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<SalesOrder> SalesOrders { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerGroup> CustomerGroups { get; set; }
        public DbSet<CustomerGroupMember> CustomerGroupMembers { get; set; }
        public DbSet<LedgerGroup> LedgerGroups { get; set; }
        public DbSet<InventoryLedger> InventoryLedgers { get; set; }
        public DbSet<StockItem> StockItems { get; set; }
        //public DbSet<PurchaseVoucher> PurchaseVouchers { get; set; }
        //public DbSet<SalesVoucher> SalesVouchers { get; set; }
        //public DbSet<PaymentVoucher> PaymentVouchers { get; set; }
        //public DbSet<ReceiptVoucher> ReceiptVouchers { get; set; }
        //public DbSet<ContraVoucher> ContraVouchers { get; set; }
        //public DbSet<JournalVoucher> JournalVouchers { get; set; }
        public DbSet<PurchaseReturnVoucher> PurchaseReturnVouchers { get; set; }
        public DbSet<SalesReturnVoucher> SalesReturnVouchers { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
    //        modelBuilder.Entity<Product>()
    //   .HasOne(p => p.ProductWarehouse)
    //   .WithMany(pw => pw.Products)
    //   .HasForeignKey(p => p.ProductWarehouseId)
    //   .OnDelete(DeleteBehavior.Restrict); // Avoid cascade error
    //        modelBuilder.Entity<Product>()
    //.HasOne(p => p.ProductWarehouse)
    //.WithMany(pw => pw.Products)
    //.HasForeignKey(p => p.ProductWarehouseId)
    //.OnDelete(DeleteBehavior.Restrict); // 🔧 Key line


        }

    }
}
