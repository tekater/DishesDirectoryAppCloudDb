using Microsoft.EntityFrameworkCore;

namespace DishesDirectoryAppCloudDb
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Dish> Dishes { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = @"
            User Id=postgres.nuprluzxqiidyxnmrohq;
            Password=17Yazg7c18gWTu8x;
            Server=aws-0-us-east-1.pooler.supabase.com;
            Port=5432;
            Database=postgres;
            ";
            optionsBuilder.UseNpgsql(connectionString);
        }
    }
}
