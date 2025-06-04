using Microsoft.EntityFrameworkCore;

namespace Mono.Student.Data.Db
{
    public class StudentDbContext(DbContextOptions<StudentDbContext> options) : DbContext(options)
    {
        public DbSet<StudentModel> Students { get; set; }
    }
}
