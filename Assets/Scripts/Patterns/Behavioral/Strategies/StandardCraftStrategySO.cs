using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CraftSystem.Core;
using UnityEngine;

namespace CraftSystem.Patterns.Behavioral
{
    // Стратегия 1: Стандартный крафт (аналог заглушки)
    [CreateAssetMenu(fileName = "StandardCraftStrategy", menuName = "CraftSystem/Strategies/Standard")]
    public class StandardCraftStrategySO : CraftStrategySO
    {
        public override string StrategyName => "Standard AI Stub";

        public override async Task<CraftResult> GenerateCraftAsync(List<ItemData> ingredients, CancellationToken token)
        {
            await Task.Delay(150, token); // Имитация работы нейросети
            int avgTier = (int)ingredients.Average(i => i.Tier);
            return new CraftResult(
                "Ледяной Клинок",
                avgTier + 1,
                "Меч, сгенерированный стандартной стратегией.",
                new List<string> { "Холод" },
                false
            );
        }
    }
}