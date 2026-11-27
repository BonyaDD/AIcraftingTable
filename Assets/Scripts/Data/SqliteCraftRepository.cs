using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using CraftSystem.Core;

namespace CraftSystem.Data
{
    public class SqliteCraftRepository : ICraftRepository
    {
        public async Task SaveCraftAsync(List<ItemData> ingredients, CraftResult result, long inferenceMs, float fps)
        {
            // Создаем короткоживущий контекст для потокобезопасности (требование ЛР №4)
            await using var db = new CraftDbContext();

            // 1. Записываем сам крафт и ингредиенты
            var record = new CraftRecordEntity
            {
                ResultItemName = result.ItemName,
                ResultTier = result.Tier,
                Description = result.Description,
                IsFallback = result.IsFallback,
                UsedIngredients = ingredients.Select(i => new IngredientLogEntity
                {
                    IngredientName = i.Name,
                    IngredientTier = i.Tier
                }).ToList()
            };

            db.CraftHistory.Add(record);

            // 2. Записываем метрику производительности
            db.PerformanceMetrics.Add(new InferenceMetricEntity
            {
                InferenceMs = inferenceMs,
                CurrentFps = fps,
                IsSuccess = !result.IsFallback
            });

            await db.SaveChangesAsync();
        }

        public async Task<List<CraftResult>> GetRecentCraftsAsync(int count = 10)
        {
            await using var db = new CraftDbContext();
            var records = await db.CraftHistory
                .OrderByDescending(c => c.CreatedAt)
                .Take(count)
                .ToListAsync();

            return records.Select(r => new CraftResult(
                r.ResultItemName,
                r.ResultTier,
                r.Description,
                new List<string>(),
                r.IsFallback
            )).ToList();
        }
    }
}