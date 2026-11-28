using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using CraftSystem.Patterns.Behavioral;

namespace CraftSystem.Core
{
    public class CraftAIController : IAIController
    {
        private CraftStrategySO _currentStrategy;
        private readonly IXRInteractor _xrInteractor;
        private readonly CraftEventChannelSO _onCraftCompletedChannel;

        public CraftAIController(
            CraftStrategySO initialStrategy,
            IXRInteractor xrInteractor,
            CraftEventChannelSO onCraftCompletedChannel)
        {
            _currentStrategy = initialStrategy;
            _xrInteractor = xrInteractor;
            _onCraftCompletedChannel = onCraftCompletedChannel;
        }

        // Метод для подмены стратегии "на лету" (Hot-Swap)
        public void SetStrategy(CraftStrategySO newStrategy)
        {
            if (newStrategy != null && _currentStrategy != newStrategy)
            {
                _currentStrategy = newStrategy;
                UnityEngine.Debug.Log($"[Strategy Hot-Swap] Активная стратегия изменена на: {_currentStrategy.StrategyName}");
            }
        }

        public async Task<CraftResult> ProcessCraftAsync(List<ItemData> ingredients)
        {
            if (ingredients == null || ingredients.Count == 0 || _currentStrategy == null)
                return new CraftResult("Куча пыли", 0, "Нет ингредиентов или стратегии", new List<string>(), true);

            _xrInteractor.SetLoadingState(true);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var stopwatch = Stopwatch.StartNew();
            CraftResult result;

            try
            {
                result = await _currentStrategy.GenerateCraftAsync(ingredients, cts.Token);
            }
            catch
            {
                result = new CraftResult("Куча пыли", 0, "Ошибка генерации", new List<string>(), true);
            }
            finally
            {
                stopwatch.Stop();
                _xrInteractor.SetLoadingState(false);
            }

            _xrInteractor.DisplayResult(result);

            // Уведомляем всех подписчиков (БД, аналитику, ачивки) через Observer
            _onCraftCompletedChannel?.RaiseEvent(new CraftCompletedEventArgs
            {
                Ingredients = ingredients,
                Result = result,
                InferenceMs = stopwatch.ElapsedMilliseconds,
                CurrentFps = 60f
            });

            return result;
        }
    }
}