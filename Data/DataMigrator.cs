using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace TobaccoShop.Data
{
    public static class DataMigrator
    {
        public static void MigrateIfNeeded()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();

            if (db.Products.Any() || db.Users.Any())
                return;

            // مهاجرت ساده: اگر فایل‌های قدیمی وجود داشت، می‌توان بعداً گسترش داد
            // فعلاً فقط دیتابیس خالی ساخته می‌شود
        }
    }
}
