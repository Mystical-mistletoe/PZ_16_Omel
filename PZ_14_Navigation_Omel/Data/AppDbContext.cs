using Microsoft.EntityFrameworkCore;
using PZ_14_Navigation_Omel.Models;


namespace PZ_14_Navigation_Omel.Data
{
    public class AppDbContext : DbContext
    {
        //автоматическое создание базы, строка подключения
        private const string ConnectionString =
            @"Server=(LocalDb)\MSSQLLocalDB;Database=PZ_15_Omel;Trusted_Connection=True;TrustServerCertificate=True;";
        
        //записи, таблица
        public DbSet<MediaItem> mediaItems => Set<MediaItem>();
        
        //подключение к бд
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer(ConnectionString);
        }
    }
}
