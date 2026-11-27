using System;
using System.Collections.Generic;
using System.Diagnostics; // Для Stopwatch
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CraftSystem.Core
{
    public class CraftAIController : IAIController
    {
        private readonly IInputProcessor _inputProcessor;
        private readonly IPredictionService _predictionService;
        private readonly IDecisionMaker _decisionMaker;
        private readonly IXRInteractor _xrInteractor;
        private readonly ICraftRepository _repository; // Репозиторий для БД

        public CraftAIController(
            IInputProcessor inputProcessor,
            IPredictionService predictionService,
            IDecisionMaker decisionMaker,
            IXRInteractor xrInteractor,
            ICraftRepository repository)
        {
            _inputProcessor = inputProcessor;
            _predictionService = predictionService;
            _decisionMaker = decisionMaker;
            _xrInteractor = xrInteractor;
            _repository = repository;
        }

        public async Task<CraftResult> ProcessCraftAsync(List<ItemData> ingredients)
        {
            if (ingredients == null || ingredients.Count == 0)
                return _decisionMaker.GetFallbackItem();

            _xrInteractor.SetLoadingState(true);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

            // Запускаем таймер замера производительности ИИ
            var stopwatch = Stopwatch.StartNew();
            CraftResult result;

            try
            {
                string prompt = _inputProcessor.BuildPrompt(ingredients);
                string rawJson = await _predictionService.PredictAsync(prompt, cts.Token);

                int avgTier = (int)Math.Round(ingredients.Average(i => i.Tier));
                result = _decisionMaker.ValidateAndApplyRules(rawJson, avgTier);
            }
            catch
            {
                // При таймауте или ошибке формируем заглушку какую-то, забыл что за херня выпадает игроку
                result = _decisionMaker.GetFallbackItem();
            }
            finally
            {
                stopwatch.Stop();
                _xrInteractor.SetLoadingState(false);
            }

            // Асинхронно сохраняем результат крафта и метрику времени в SQLite
            // Передаем базовый FPS или реальный замер из Unity
            await _repository.SaveCraftAsync(ingredients, result, stopwatch.ElapsedMilliseconds, 60f);

            _xrInteractor.DisplayResult(result);
            return result;
        }
    }
}