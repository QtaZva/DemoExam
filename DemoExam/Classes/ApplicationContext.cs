using DemoExam.Models;
using Microsoft.EntityFrameworkCore;

namespace YourNamespace
{
    public class ApplicationDbContext : DbContext
    {

        public DbSet<Partner> Partners { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Workforce> Workforce { get; set; }
        public DbSet<Access> Access { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Warehouse> Warehouse { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Product> Products { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Partner)
                .WithMany()
                .HasForeignKey(o => o.PartnerId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Manager)
                .WithMany()
                .HasForeignKey(o => o.ManagerId);

            modelBuilder.Entity<Material>()
                .HasOne(m => m.Supplier)
                .WithMany()
                .HasForeignKey(m => m.SupplierId);

            modelBuilder.Entity<Workforce>()
                .HasOne(w => w.Employee)
                .WithMany()
                .HasForeignKey(w => w.EmployeeId);

            modelBuilder.Entity<Access>()
                .HasOne(a => a.Employee)
                .WithMany()
                .HasForeignKey(a => a.EmployeeId);

            modelBuilder.Entity<Warehouse>()
                .HasOne(w => w.Material)
                .WithMany()
                .HasForeignKey(w => w.MaterialId);
        }
    }
}
