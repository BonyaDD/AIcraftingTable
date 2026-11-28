using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CraftSystem.Core;
using UnityEngine;

namespace CraftSystem.Patterns.Behavioral
{
    public abstract class CraftStrategySO : ScriptableObject
    {
        public abstract string StrategyName { get; }
        public abstract Task<CraftResult> GenerateCraftAsync(List<ItemData> ingredients, CancellationToken token);
    }
}