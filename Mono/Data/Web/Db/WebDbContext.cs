using Microsoft.EntityFrameworkCore;

namespace Mono.Data.Web.Db
{
    public class WebDbContext : DbContext
    {
        public WebDbContext(DbContextOptions<WebDbContext> options) : base(options) { }
        public DbSet<ShoppingCardModel> Web_ShoppingCards { get; set; }
        public DbSet<CourseModel> Web_Courses { get; set; }
    }
}
