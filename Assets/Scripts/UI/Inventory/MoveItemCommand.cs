using CraftSystem.Patterns.Behavioral;
using System.Threading.Tasks;

namespace CraftSystem.UI.Inventory
{
    public class MoveItemCommand : ICommand
    {
        private readonly InventorySlotUI _fromSlot;
        private readonly InventorySlotUI _toSlot;

        public MoveItemCommand(InventorySlotUI fromSlot, InventorySlotUI toSlot)
        {
            _fromSlot = fromSlot;
            _toSlot = toSlot;
        }

        public Task ExecuteAsync()
        {
            // Меняем предметы между слотами (или переносим в пустой слот)
            var itemFrom = _fromSlot.CurrentItem;
            var itemTo = _toSlot.CurrentItem;

            _toSlot.SetItem(itemFrom);
            _fromSlot.SetItem(itemTo);
            return Task.CompletedTask;
        }

        public void Undo()
        {
            // Возвращаем всё как было
            var itemFrom = _fromSlot.CurrentItem;
            var itemTo = _toSlot.CurrentItem;

            _fromSlot.SetItem(itemTo);
            _toSlot.SetItem(itemFrom);
        }
    }
}