using Microsoft.EntityFrameworkCore;

namespace Mono.Bill.Data.Db
{
    public class BillDbContext(DbContextOptions<BillDbContext> options) : DbContext(options)
    {
        public DbSet<WalletModel> Bill_Wallets { get; set; }
        public DbSet<CourseModel> Bill_Courses { get; set; }
        public DbSet<ShoppingCardModel> Bill_ShoppingCards { get; set; }
        public DbSet<ExternalPaymentModel> Bill_ExternalPayments { get; set; }
    }
}
