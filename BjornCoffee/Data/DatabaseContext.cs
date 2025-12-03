using BjornCoffee.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace BjornCoffee.Data
{
    public class DatabaseContext:DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Branches> Branches { get; set; }
        public DbSet<Franchise> Franchises { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<Slider> Slider { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ContactForm> ContactForms { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                password = "xyz123456"
            });
        }
    }
}
