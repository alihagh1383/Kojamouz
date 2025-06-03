using Microsoft.EntityFrameworkCore;

namespace Mono.Auth.Data.Db
{
    public class AuthDbcontext(DbContextOptions<AuthDbcontext> options) : DbContext(options)
    {
        public DbSet<UserModel> Auth_Users { get; set; }
        public DbSet<RoleModel> Auth_Roles { get; set; }
    }
}
