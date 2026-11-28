using System.Collections.Generic;
using System.Threading.Tasks;
using CraftSystem.Core;
using UnityEngine;

namespace CraftSystem.Patterns.Behavioral
{
    public interface ICommand
    {
        Task ExecuteAsync();
        void Undo();
    }

    public class CraftItemCommand : ICommand
    {
        private readonly CraftAIController _controller;
        private readonly List<ItemData> _ingredients;
        private readonly IXRInteractor _uiInteractor;
        private CraftResult _executedResult;

        public CraftItemCommand(CraftAIController controller, List<ItemData> ingredients, IXRInteractor uiInteractor)
        {
            _controller = controller;
            _ingredients = ingredients;
            _uiInteractor = uiInteractor;
        }

        public async Task ExecuteAsync()
        {
            _executedResult = await _controller.ProcessCraftAsync(_ingredients);
        }

        public void Undo()
        {
            if (_executedResult == null) return;

            Debug.Log($"[Command Undo] Отмена крафта предмета: '{_executedResult.ItemName}'. Ингредиенты возвращены в инвентарь.");
            _uiInteractor.DisplayResult(new CraftResult(
                "Действие отменено (Undo)",
                0,
                $"Предмет '{_executedResult.ItemName}' распылён обратно на компоненты.",
                new List<string>(),
                true
            ));
            _executedResult = null;
        }
    }
}