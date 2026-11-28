using UnityEngine;
using UnityEngine.EventSystems;
using CraftSystem.Core;

namespace CraftSystem.UI.Inventory
{
    public class InventorySlotUI : MonoBehaviour, IDropHandler
    {
        [Header("Slot Settings")]
        public bool isWorkbenchSlot; // Галочка true для слотов верстака
        [SerializeField] private DraggableItemUI itemView;

        public ItemData CurrentItem { get; private set; }
        public UnityXRInteractor Interactor { get; set; }

        public void SetItem(ItemData item)
        {
            CurrentItem = item;
            if (itemView == null) return;

            if (item != null)
            {
                itemView.gameObject.SetActive(true);
                itemView.Setup(this, item.Name, item.Tier);
                ResetVisualPosition();
            }
            else
            {
                itemView.gameObject.SetActive(false);
            }
        }

        public void ResetVisualPosition()
        {
            if (itemView != null)
            {
                itemView.transform.SetParent(transform);
                itemView.transform.localPosition = Vector3.zero;
            }
        }

        public void OnDrop(PointerEventData eventData)
        {
            var dragged = eventData.pointerDrag?.GetComponent<DraggableItemUI>();
            if (dragged == null || dragged.ParentSlot == this) return;

            // Выполняем перенос через паттерн Команда!
            if (Interactor != null)
            {
                var moveCmd = new MoveItemCommand(dragged.ParentSlot, this);
                Interactor.ExecuteCommand(moveCmd);
            }
        }
    }
}