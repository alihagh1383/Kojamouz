using Microsoft.EntityFrameworkCore;

namespace Mono.Institute.Data.Db
{
    public class InstituteDbContext : DbContext
    {
        public InstituteDbContext(DbContextOptions<InstituteDbContext> options) : base(options)
        {

        }
        public DbSet<InstituteModel> Institute_Institutes { get; set; }
        public DbSet<CourseModel> Institute_Courses { get; set; }
        public DbSet<CategoryModel> Institute_Categories { get; set; }
        public DbSet<ProfessorModel> Institute_Professors { get; set; }
        public DbSet<LocationRangeModel> Institute_LocationRanges { get; set; }
    }
}
