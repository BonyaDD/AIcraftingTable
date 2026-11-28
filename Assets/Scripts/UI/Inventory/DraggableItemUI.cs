using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace CraftSystem.UI.Inventory
{
    [RequireComponent(typeof(CanvasGroup))]
    public class DraggableItemUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TextMeshProUGUI labelText;
        [SerializeField] private Image backgroundImage;

        public InventorySlotUI ParentSlot { get; private set; }
        private CanvasGroup _canvasGroup;
        private Transform _rootCanvas;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            _rootCanvas = GetComponentInParent<Canvas>().transform;
        }

        public void Setup(InventorySlotUI slot, string itemName, int tier)
        {
            ParentSlot = slot;
            if (labelText != null)
                labelText.text = $"{itemName}\n<size=70%>(Tier {tier})</size>";

            // Лёгкая цветовая дифференциация по тиру
            if (backgroundImage != null)
                backgroundImage.color = tier switch
                {
                    1 => new Color(0.35f, 0.38f, 0.42f),
                    2 => new Color(0.22f, 0.45f, 0.32f),
                    _ => new Color(0.45f, 0.30f, 0.55f)
                };
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (ParentSlot == null || ParentSlot.CurrentItem == null) return;

            transform.SetParent(_rootCanvas); // Выносим поверх всех ячеек
            transform.SetAsLastSibling();
            _canvasGroup.blocksRaycasts = false; // Чтобы луч мыши видел слот под курсором
            _canvasGroup.alpha = 0.8f;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (ParentSlot == null || ParentSlot.CurrentItem == null) return;
            transform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.alpha = 1f;
            ParentSlot.ResetVisualPosition();
        }
    }
}