using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CraftSystem.Core;
using UnityEngine;

namespace CraftSystem.Patterns.Behavioral
{
    // Стратегия 2: Хардкорный / Алхимический синтез (для проверки Hot-Swap)
    [CreateAssetMenu(fileName = "HardcoreCraftStrategy", menuName = "CraftSystem/Strategies/Hardcore")]
    public class HardcoreCraftStrategySO : CraftStrategySO
    {
        public override string StrategyName => "Hardcore Alchemy";

        public override async Task<CraftResult> GenerateCraftAsync(List<ItemData> ingredients, CancellationToken token)
        {
            await Task.Delay(50, token);
            string combinedName = string.Join(" + ", ingredients.Select(i => i.Name));
            return new CraftResult(
                $"Проклятый артефакт ({combinedName})",
                5,
                "Создано в режиме повышенной сложности (Hot-Swap).",
                new List<string> { "Хаос", "Риск" },
                false
            );
        }
    }
}