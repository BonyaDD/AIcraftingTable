using System;
using System.Collections.Generic;

namespace CraftSystem.Data
{
    // Таблица 1: История скрафченных предметов
    public class CraftRecordEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ResultItemName { get; set; }
        public int ResultTier { get; set; }
        public string Description { get; set; }
        public bool IsFallback { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Связь 1-ко-многим: один крафт -> много потраченных ингредиентов
        public List<IngredientLogEntity> UsedIngredients { get; set; } = new();
    }

    // Таблица 2: Использованные ингредиенты (для нормализации 3НФ)
    public class IngredientLogEntity
    {
        public int Id { get; set; }
        public string IngredientName { get; set; }
        public int IngredientTier { get; set; }

        // Внешний ключ (FK)
        public Guid CraftRecordId { get; set; }
        public CraftRecordEntity CraftRecord { get; set; }
    }

    // Таблица 3: Телеметрия и метрики ИИ (требование ЛР №4)
    public class InferenceMetricEntity
    {
        public int Id { get; set; }
        public long InferenceMs { get; set; }
        public float CurrentFps { get; set; }
        public bool IsSuccess { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}