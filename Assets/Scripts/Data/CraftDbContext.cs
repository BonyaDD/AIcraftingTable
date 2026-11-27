using System.IO;
using Microsoft.EntityFrameworkCore;
using UnityEngine;

namespace CraftSystem.Data
{
    public class CraftDbContext : DbContext
    {
        public DbSet<CraftRecordEntity> CraftHistory { get; set; }
        public DbSet<IngredientLogEntity> UsedIngredients { get; set; }
        public DbSet<InferenceMetricEntity> PerformanceMetrics { get; set; }

        public CraftDbContext()
        {
            // Автоматически создает файл БД и все таблицы при первом запуске
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string dbPath = Path.Combine(Application.persistentDataPath, "craft_history.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CraftRecordEntity>()
                .HasMany(c => c.UsedIngredients)
                .WithOne(i => i.CraftRecord)
                .HasForeignKey(i => i.CraftRecordId);
        }
    }
}