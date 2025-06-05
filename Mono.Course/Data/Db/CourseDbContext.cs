using Microsoft.EntityFrameworkCore;


namespace Mono.Course.Data.Db
{
    public class CourseDbContext(DbContextOptions<CourseDbContext> options) : DbContext(options)
    {
        public DbSet<CourseStudentModel> Course_CourseStudents { get; set; }
        public DbSet<CourseModel> Course_Courses { get; set; }
        public DbSet<CategoryModel> Course_Categories { get; set; }
        public DbSet<LocationRangeModel> Course_LocationRanges { get; set; }
        public DbSet<InstituteModel> Course_Institutes { get; set; }
        public DbSet<ProfessorModel> Course_Professors { get; set; }
    }
}
