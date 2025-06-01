using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Data.Auth.Db
{
    public class AuthDbcontext : DbContext
    {
        public AuthDbcontext(DbContextOptions<AuthDbcontext> options) : base(options)
        {

        }
        public DbSet<UserModel> Auth_Users { get; set; }
        public DbSet<RoleModel> Auth_Roles { get; set; }
    }
}
