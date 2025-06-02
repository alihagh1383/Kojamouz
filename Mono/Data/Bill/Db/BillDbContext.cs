using Microsoft.EntityFrameworkCore;

namespace Mono.Data.Bill.Db
{
    public class BillDbContext : DbContext
    {
        public BillDbContext(DbContextOptions<BillDbContext> options) : base(options) { }
        public DbSet<WalletModel> Bill_Wallets { get; set; }
        public DbSet<CourseModel> Bill_Courses { get; set; }
        public DbSet<ShoppingCardModel> Bill_ShoppingCards { get; set; }
        public DbSet<ExternalPaymentModel> Bill_ExternalPayments { get; set; }
    }
}
