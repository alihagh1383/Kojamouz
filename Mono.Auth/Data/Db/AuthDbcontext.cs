using Microsoft.EntityFrameworkCore;

namespace Mono.Auth.Data.Db
{
    public class AuthDbcontext(DbContextOptions<AuthDbcontext> options) : DbContext(options)
    {
        public DbSet<UserModel> Auth_Users { get; set; }
        public DbSet<RoleModel> Auth_Roles { get; set; }
        public DbSet<InstituteModel> Auth_Institute { get; set; }
        public DbSet<ProfessorModel> Auth_Professor { get; set; }
        public DbSet<StudentModel> Auth_Student { get; set; }
        public DbSet<DataModel> Datas { get; set; }
    }
}
