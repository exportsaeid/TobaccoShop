using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using TobaccoShop.Models;

namespace TobaccoShop.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Invoice> Invoices { get; set; } = null!;
        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;
        public DbSet<Payroll> Payrolls { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<MiscellaneousExpense> MiscExpenses { get; set; } = null!;
        public DbSet<Purchase> Purchases { get; set; } = null!;
        public DbSet<Stocktake> Stocktakes { get; set; } = null!;

        public static string DbPath
        {
            get
            {
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "TobaccoShopData");
                Directory.CreateDirectory(folder);
                return Path.Combine(folder, "tobaccoshop.db");
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Invoice>(e =>
            {
                e.OwnsMany(i => i.Items, b => { b.ToTable("InvoiceItems"); b.WithOwner().HasForeignKey("InvoiceId"); });
                e.OwnsMany(i => i.Payments, b => { b.ToTable("InvoicePayments"); b.WithOwner().HasForeignKey("InvoiceId"); });
            });

            modelBuilder.Entity<Purchase>(e =>
            {
                e.OwnsMany(p => p.Items, b => { b.ToTable("PurchaseItems"); b.WithOwner().HasForeignKey("PurchaseId"); });
            });

            modelBuilder.Entity<Stocktake>(e =>
            {
                e.OwnsMany(s => s.Items, b => { b.ToTable("StocktakeItems"); b.WithOwner().HasForeignKey("StocktakeId"); });
            });

            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode);
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        }
    }
}
