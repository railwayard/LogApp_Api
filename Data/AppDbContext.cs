// using Microsoft.EntityFrameworkCore;
// using LogApp.Api.Models.Identity;

// namespace LogApp.Api.Data
// {
//     public class AppDbContext : DbContext
//     {
//         public AppDbContext(DbContextOptions<AppDbContext> options)
//             : base(options) { }

//         public DbSet<User> Users { get; set; }
//         public DbSet<Role> Roles { get; set; }
//     }
// }



using Microsoft.EntityFrameworkCore;
using LogApp.Api.Models.Identity;

namespace LogApp.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Security" },
                new Role { Id = 3, Name = "User" }
            );
        }
    }
}
