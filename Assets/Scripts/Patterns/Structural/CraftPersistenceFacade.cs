using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CraftSystem.Core;
using UnityEngine;

namespace CraftSystem.Patterns.Structural
{
    public interface IGameStateStorage
    {
        Task SaveCraftSessionAsync(List<ItemData> ingredients, CraftResult result, long inferenceMs, float fps);
        Task<List<CraftResult>> LoadRecentHistoryAsync(int count = 10);
        void SaveDifficultySetting(string mode);
        string LoadDifficultySetting();
    }

    public class CraftPersistenceFacade : IGameStateStorage
    {
        private readonly ICraftRepository _craftRepository;
        private readonly string _settingsPath;

        public CraftPersistenceFacade(ICraftRepository craftRepository)
        {
            _craftRepository = craftRepository;
            _settingsPath = Path.Combine(Application.persistentDataPath, "craft_settings.json");
        }

        public async Task SaveCraftSessionAsync(List<ItemData> ingredients, CraftResult result, long inferenceMs, float fps)
        {
            await _craftRepository.SaveCraftAsync(ingredients, result, inferenceMs, fps);
        }

        public async Task<List<CraftResult>> LoadRecentHistoryAsync(int count = 10)
        {
            return await _craftRepository.GetRecentCraftsAsync(count);
        }

        // Сохранение настроек в JSON (для демонстрации Hot-Swap настроек на защите)
        public void SaveDifficultySetting(string mode)
        {
            File.WriteAllText(_settingsPath, $"{{\"difficulty\":\"{mode}\"}}");
        }

        public string LoadDifficultySetting()
        {
            if (!File.Exists(_settingsPath))
                SaveDifficultySetting("Normal");
            return File.ReadAllText(_settingsPath);
        }
    }
}