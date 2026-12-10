using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TobaccoShop.Data;
using TobaccoShop.Models;

namespace TobaccoShop.Services
{
    public class TobaccoShopService
    {
        private readonly AppDbContext _db;
        public UserSession CurrentUser { get; set; } = new UserSession();

        public TobaccoShopService()
        {
            _db = new AppDbContext();
            DataMigrator.MigrateIfNeeded();
            _db.Database.EnsureCreated();
        }

        public bool HasAnyUser() => _db.Users.Any();

        public bool Login(string username, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Username == username && u.IsActive);
            if (user != null && SecurityHelper.VerifyPassword(password, user.Password))
            {
                CurrentUser = new UserSession
                {
                    UserId = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role,
                    LoginTime = DateTime.Now
                };
                user.LastLogin = DateTime.Now;
                _db.SaveChanges();
                return true;
            }
            CurrentUser = new UserSession();
            return false;
        }

        public void Logout() => CurrentUser = new UserSession();
        public bool IsAuthenticated() => CurrentUser.IsAuthenticated;
        public bool IsAdmin() => CurrentUser.IsAdmin;

        public void CreateFirstAdmin(string username, string password, string fullName)
        {
            if (HasAnyUser()) return;
            _db.Users.Add(new User
            {
                Username = username,
                Password = SecurityHelper.HashPassword(password),
                FullName = fullName,
                Role = "Admin",
                IsActive = true
            });
            _db.SaveChanges();
        }

        public List<TobaccoShop.Models.User> GetUsers(bool activeOnly = true)
        {
            var q = _db.Users.AsQueryable();
            if (activeOnly) q = q.Where(u => u.IsActive);
            return q.ToList();
        }

        public void AddUser(TobaccoShop.Models.User user)
        {
            user.Password = SecurityHelper.HashPassword(user.Password);
            _db.Users.Add(user);
            _db.SaveChanges();
        }

        public void UpdateUser(TobaccoShop.Models.User user)
        {
            var existing = _db.Users.Find(user.Id);
            if (existing == null) return;
            existing.FullName = user.FullName;
            existing.Role = user.Role;
            existing.IsActive = user.IsActive;
            if (!string.IsNullOrEmpty(user.Password) && user.Password.Length < 50)
                existing.Password = SecurityHelper.HashPassword(user.Password);
            _db.SaveChanges();
        }

        public void ChangePassword(int userId, string newPassword)
        {
            var user = _db.Users.Find(userId);
            if (user == null) return;
            user.Password = SecurityHelper.HashPassword(newPassword);
            _db.SaveChanges();
        }

        public List<Product> GetProducts() => _db.Products.AsNoTracking().ToList();
        public Product? GetProductById(int id) => _db.Products.Find(id);
        public Product? GetProductByBarcode(string barcode) => _db.Products.FirstOrDefault(p => p.Barcode == barcode);

        public void AddProduct(Product p) { _db.Products.Add(p); _db.SaveChanges(); }
        public void UpdateProduct(Product p) { _db.Products.Update(p); _db.SaveChanges(); }
        public void DeleteProduct(int id)
        {
            var p = _db.Products.Find(id);
            if (p != null) { _db.Products.Remove(p); _db.SaveChanges(); }
        }

        public void UpdateStock(int productId, double delta)
        {
            var p = _db.Products.Find(productId);
            if (p == null) return;
            p.Stock += delta;
            if (p.Stock < 0) p.Stock = 0;
        }

        public List<Invoice> GetInvoices() =>
            _db.Invoices.Include(i => i.Items).Include(i => i.Payments)
               .AsNoTracking().OrderByDescending(i => i.OrderDate).ToList();

        public Invoice? GetInvoiceById(int id) =>
            _db.Invoices.Include(i => i.Items).Include(i => i.Payments)
               .AsNoTracking().FirstOrDefault(i => i.Id == id);

        public void AddInvoice(Invoice inv)
        {
            using var tx = _db.Database.BeginTransaction();
            try
            {
                foreach (var item in inv.Items)
                    UpdateStock(item.ProductId, -item.Quantity);
                _db.Invoices.Add(inv);
                _db.SaveChanges();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public void UpdateInvoice(Invoice inv)
        {
            _db.ChangeTracker.Clear();

            var old = _db.Invoices.Include(i => i.Items).Include(i => i.Payments)
                .FirstOrDefault(i => i.Id == inv.Id);
            if (old == null) return;

            using var tx = _db.Database.BeginTransaction();
            try
            {
                foreach (var item in old.Items.ToList())
                    UpdateStock(item.ProductId, item.Quantity);

                old.CustomerName = inv.CustomerName;
                old.OrderDate = inv.OrderDate;
                old.IsSettled = inv.IsSettled;
                old.PayMethod = inv.PayMethod;

                old.Items.Clear();
                foreach (var item in inv.Items)
                {
                    old.Items.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Unit = item.Unit,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        CostPrice = item.CostPrice,
                        IsManualPrice = item.IsManualPrice
                    });
                    UpdateStock(item.ProductId, -item.Quantity);
                }

                old.Payments.Clear();
                foreach (var p in inv.Payments)
                {
                    old.Payments.Add(new Payment
                    {
                        Method = p.Method,
                        Amount = p.Amount,
                        PaymentDate = p.PaymentDate
                    });
                }

                _db.SaveChanges();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public void DeleteInvoice(int id)
        {
            var inv = GetInvoiceById(id);
            if (inv == null) return;
            using var tx = _db.Database.BeginTransaction();
            try
            {
                foreach (var item in inv.Items) UpdateStock(item.ProductId, item.Quantity);
                _db.Invoices.Remove(inv);
                _db.SaveChanges();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public List<Employee> GetEmployees(bool activeOnly = true)
        {
            var q = _db.Employees.AsQueryable();
            if (activeOnly) q = q.Where(e => e.IsActive);
            return q.ToList();
        }
        public void AddEmployee(Employee e) { _db.Employees.Add(e); _db.SaveChanges(); }
        public void UpdateEmployee(Employee e) { _db.Employees.Update(e); _db.SaveChanges(); }
        public void DeleteEmployee(int id)
        {
            var e = _db.Employees.Find(id);
            if (e != null) { _db.Employees.Remove(e); _db.SaveChanges(); }
        }

        public List<Attendance> GetAttendances() => _db.Attendances.ToList();
        public void AddAttendance(Attendance a) { _db.Attendances.Add(a); _db.SaveChanges(); }
        public void UpdateAttendance(Attendance a) { _db.Attendances.Update(a); _db.SaveChanges(); }

        public List<Payroll> GetPayrolls() => _db.Payrolls.ToList();
        public void AddPayroll(Payroll p) { _db.Payrolls.Add(p); _db.SaveChanges(); }
        public void UpdatePayroll(Payroll p) { _db.Payrolls.Update(p); _db.SaveChanges(); }

        public List<MiscellaneousExpense> GetMiscExpenses() => _db.MiscExpenses.ToList();
        public void AddMiscExpense(MiscellaneousExpense e) { _db.MiscExpenses.Add(e); _db.SaveChanges(); }

        public List<Purchase> GetPurchases() =>
            _db.Purchases.Include(p => p.Items).OrderByDescending(p => p.PurchaseDate).ToList();

        public void AddPurchase(Purchase pur)
        {
            using var tx = _db.Database.BeginTransaction();
            try
            {
                foreach (var item in pur.Items) UpdateStock(item.ProductId, item.Quantity);
                _db.Purchases.Add(pur);
                _db.SaveChanges();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public List<Stocktake> GetStocktakes() =>
            _db.Stocktakes.Include(s => s.Items).OrderByDescending(s => s.Date).ToList();

        public void AddStocktake(Stocktake st)
        {
            using var tx = _db.Database.BeginTransaction();
            try
            {
                foreach (var item in st.Items)
                {
                    var p = _db.Products.Find(item.ProductId);
                    if (p != null) p.Stock = item.ActualStock;
                }
                _db.Stocktakes.Add(st);
                _db.SaveChanges();
                tx.Commit();
            }
            catch { tx.Rollback(); throw; }
        }

        public double GetTotalSales(DateTime from, DateTime to) =>
            _db.Invoices.Where(i => i.OrderDate >= from && i.OrderDate <= to)
                        .SelectMany(i => i.Items).Sum(x => x.Quantity * x.UnitPrice);

        public double GetTotalMiscExpenses(DateTime from, DateTime to) =>
            _db.MiscExpenses.Where(e => e.Date >= from && e.Date <= to).Sum(e => e.Amount);

        public double GetTotalExpenses(DateTime from, DateTime to) => GetTotalMiscExpenses(from, to);

        public double GetTotalPurchaseCosts(DateTime from, DateTime to) =>
            _db.Purchases.Where(p => p.PurchaseDate >= from && p.PurchaseDate <= to)
                         .SelectMany(p => p.Items).Sum(i => i.Quantity * i.UnitPurchasePrice);

        public double GetTotalPayroll(DateTime from, DateTime to) =>
            _db.Payrolls.Where(p => p.IsPaid && p.PaymentDate >= from && p.PaymentDate <= to).Sum(p => p.NetSalary);

        public double GetTotalCogs(DateTime from, DateTime to) =>
            _db.Invoices.Where(i => i.OrderDate >= from && i.OrderDate <= to)
                        .SelectMany(i => i.Items).Sum(item => item.Quantity * item.CostPrice);

        public int GetInvoiceCount(DateTime from, DateTime to) =>
            _db.Invoices.Count(i => i.OrderDate >= from && i.OrderDate <= to);

        // Backup
        public string GetDefaultBackupFolder()
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TobaccoShopData", "Backups");
            Directory.CreateDirectory(folder);
            return folder;
        }

        public void CreateAutomaticBackup()
        {
            try
            {
                var dir = GetDefaultBackupFolder();
                var dest = Path.Combine(dir, $"AutoBackup_{DateTime.Now:yyyyMMdd_HHmmss}.db");
                BackupTo(dest);
                foreach (var f in Directory.GetFiles(dir, "AutoBackup_*.db").OrderByDescending(x => x).Skip(10))
                    try { File.Delete(f); } catch { }
            }
            catch { }
        }

        public void BackupTo(string path)
        {
            _db.Database.CloseConnection();
            File.Copy(AppDbContext.DbPath, path, true);
            _db.Database.OpenConnection();
        }

        public void RestoreFrom(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException();
            _db.Database.CloseConnection();
            _db.Dispose();
            File.Copy(path, AppDbContext.DbPath, true);
        }
    }

    public static class Shop
    {
        private static TobaccoShopService? _instance;
        public static TobaccoShopService Instance => _instance ??= new TobaccoShopService();
    }
}
