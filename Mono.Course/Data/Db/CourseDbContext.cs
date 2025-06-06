using Microsoft.EntityFrameworkCore;


namespace Mono.Course.Data.Db
{
    public class CourseDbContext(DbContextOptions<CourseDbContext> options) : DbContext(options)
    {
        public DbSet<CourseModel> Course_Courses { get; set; }
        public DbSet<CategoryModel> Course_Categories { get; set; }
        public DbSet<LocationRangeModel> Course_LocationRanges { get; set; }
    }
}
