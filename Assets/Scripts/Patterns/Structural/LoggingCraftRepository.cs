using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using CraftSystem.Core;
using Debug = UnityEngine.Debug;

namespace CraftSystem.Patterns.Structural
{
    public class LoggingCraftRepository : ICraftRepository
    {
        private readonly ICraftRepository _innerRepository;

        public LoggingCraftRepository(ICraftRepository innerRepository)
        {
            _innerRepository = innerRepository;
        }

        public async Task SaveCraftAsync(List<ItemData> ingredients, CraftResult result, long inferenceMs, float fps)
        {
            var sw = Stopwatch.StartNew();
            Debug.Log($"[DB Decorator] Начало сохранения крафта: '{result.ItemName}'...");

            await _innerRepository.SaveCraftAsync(ingredients, result, inferenceMs, fps);

            sw.Stop();
            Debug.Log($"[DB Decorator] Крафт '{result.ItemName}' записан в SQLite за {sw.ElapsedMilliseconds} мс.");
        }

        public async Task<List<CraftResult>> GetRecentCraftsAsync(int count = 10)
        {
            Debug.Log($"[DB Decorator] Запрос последних {count} крафтов из БД...");
            return await _innerRepository.GetRecentCraftsAsync(count);
        }
    }
}