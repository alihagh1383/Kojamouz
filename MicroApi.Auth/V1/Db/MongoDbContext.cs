using MicroApi.Auth.V1.DbModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using System.Net.NetworkInformation;
using System.Xml;

namespace MicroApi.Auth.V1.Db
{
    public class MongoDbContext : DbContext
    {
        public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options)
        {
            Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
        }
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentModel>(p =>
            {
                p.HasOne(p => p.User).WithOne().HasForeignKey<UserModel>(p => p.StudentId);
            });
            modelBuilder.Entity<UserModel>(p =>
            {
                p.HasOne(p => p.Student).WithOne().HasForeignKey<StudentModel>(p => p.UserId);
                p.HasOne(p => p.Professor).WithOne().HasForeignKey<ProfessorModel>(p => p.UserId);
                p.HasOne(p => p.Marketer).WithOne().HasForeignKey<MarketerModel>(p => p.UserId);
            });

            base.OnModelCreating(modelBuilder);
        }
        public DbSet<UserModel> Auth_Users { get; set; }
        public DbSet<StudentModel> Auth_Students { get; set; }

        public void Track()
        {
            foreach (var entry in ChangeTracker.Entries<StudentModel>().Where(p => p.State == EntityState.Modified || p.State == EntityState.Added))
            {
                if (entry.Entity.User is not null) entry.Entity.UserId = entry.Entity.User?.Id ?? Guid.Empty;
            }
            foreach (var entry in ChangeTracker.Entries<UserModel>().Where(p => p.State == EntityState.Modified || p.State == EntityState.Added))
            {
                if (entry.Entity.Student is not null) entry.Entity.StudentId = entry.Entity.Student?.Id ?? Guid.Empty;
                if (entry.Entity.Professor is not null) entry.Entity.ProfessorId = entry.Entity.Professor?.Id ?? Guid.Empty;
                if (entry.Entity.Marketer is not null) entry.Entity.MarketerId = entry.Entity.Marketer?.Id ?? Guid.Empty;
            }
        }

        public override int SaveChanges() { Track(); return base.SaveChanges(); }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) { Track(); return await base.SaveChangesAsync(cancellationToken); }

    }


}

