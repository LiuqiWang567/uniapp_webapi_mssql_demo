using Microsoft.EntityFrameworkCore;

namespace webAPI_demo.Models
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 本地数据库连接字符串（直接用！）
            optionsBuilder.UseSqlServer("Server=.;Database=MyTestDB;Trusted_Connection=True;TrustServerCertificate=True");
        }

        // 对应数据库的 Users 表
        public DbSet<User> Users => Set<User>();
    }
}
