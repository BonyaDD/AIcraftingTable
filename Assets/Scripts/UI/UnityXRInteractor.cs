using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CraftSystem.Core;
using CraftSystem.Data;
using CraftSystem.Patterns.Structural;
using CraftSystem.Patterns.Behavioral;
using CraftSystem.UI.Inventory;

public class UnityXRInteractor : MonoBehaviour, IXRInteractor
{
    [Header("UI Controls")]
    [SerializeField] private Button craftButton;
    [SerializeField] private Button undoButton;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private GameObject loadingIndicator;

    [Header("Workbench & Inventory Grid (3x5)")]
    [SerializeField] private List<InventorySlotUI> workbenchSlots; // 2 или 3 слота сверху
    [SerializeField] private Transform inventoryGridParent;        // Панель с GridLayoutGroup (5 колонок)
    [SerializeField] private InventorySlotUI slotPrefab;           // Префаб одной ячейки

    [Header("Patterns Configuration (Lab 5)")]
    [SerializeField] private CraftStrategySO activeStrategy;
    [SerializeField] private CraftEventChannelSO onCraftCompletedEvent;

    private CraftAIController _controller;
    private IGameStateStorage _storageFacade;
    private readonly Stack<ICommand> _commandHistory = new();
    private readonly List<InventorySlotUI> _inventorySlots = new();

    private void Start()
    {
        ICraftRepository baseRepo = new SqliteCraftRepository();
        ICraftRepository loggedRepo = new LoggingCraftRepository(baseRepo);
        _storageFacade = new CraftPersistenceFacade(loggedRepo);

        _controller = new CraftAIController(activeStrategy, this, onCraftCompletedEvent);

        if (onCraftCompletedEvent != null)
            onCraftCompletedEvent.OnEventRaised += HandleCraftCompleted;

        if (craftButton != null) craftButton.onClick.AddListener(OnCraftButtonClicked);
        if (undoButton != null) undoButton.onClick.AddListener(OnUndoButtonClicked);

        InitializeInventoryGrid();
    }

    private void InitializeInventoryGrid()
    {
        // Настраиваем слоты верстака
        foreach (var wbSlot in workbenchSlots)
        {
            wbSlot.isWorkbenchSlot = true;
            wbSlot.Interactor = this;
            wbSlot.SetItem(null);
        }

        // Создаём сетку 3x5 = 15 ячеек инвентаря
        for (int i = 0; i < 15; i++)
        {
            var slot = Instantiate(slotPrefab, inventoryGridParent);
            slot.isWorkbenchSlot = false;
            slot.Interactor = this;
            slot.SetItem(null);
            _inventorySlots.Add(slot);
        }

        // Заполняем первые ячейки тестовыми предметами
        _inventorySlots[0].SetItem(new ItemData("1", "Ржавый меч", 1, new List<string> { "Старый" }));
        _inventorySlots[1].SetItem(new ItemData("2", "Волчий клык", 2, new List<string> { "Острый" }));
        _inventorySlots[2].SetItem(new ItemData("3", "Кристалл льда", 3, new List<string> { "Магия" }));
        _inventorySlots[3].SetItem(new ItemData("4", "Древняя руна", 3, new List<string> { "Древний" }));
        _inventorySlots[4].SetItem(new ItemData("5", "Уголь", 1, new List<string> { "Огонь" }));
    }

    private void Update()
    {
        if (_controller != null && activeStrategy != null)
            _controller.SetStrategy(activeStrategy);
    }

    // Единая точка выполнения команд (и крафта, и перетаскивания)
    public async void ExecuteCommand(ICommand command)
    {
        await command.ExecuteAsync();
        _commandHistory.Push(command);
    }

    private void OnCraftButtonClicked()
    {
        // Собираем только те предметы, которые игрок перетащил на верстак
        var ingredients = GetSelectedItems();
        if (ingredients.Count == 0)
        {
            DisplayResult(new CraftResult("Пустой верстак", 0, "Перетащите предметы из инвентаря в слоты верстака!", new List<string>(), true));
            return;
        }

        ICommand craftCommand = new CraftItemCommand(_controller, ingredients, this);
        ExecuteCommand(craftCommand);
    }

    private void OnUndoButtonClicked()
    {
        if (_commandHistory.Count > 0)
        {
            ICommand lastCommand = _commandHistory.Pop();
            lastCommand.Undo();
        }
    }

    private async void HandleCraftCompleted(CraftCompletedEventArgs args)
    {
        await _storageFacade.SaveCraftSessionAsync(args.Ingredients, args.Result, args.InferenceMs, args.CurrentFps);
    }

    private void OnDestroy()
    {
        if (onCraftCompletedEvent != null)
            onCraftCompletedEvent.OnEventRaised -= HandleCraftCompleted;
    }

    public List<ItemData> GetSelectedItems()
    {
        return workbenchSlots
            .Where(s => s.CurrentItem != null)
            .Select(s => s.CurrentItem)
            .ToList();
    }

    public void SetLoadingState(bool isLoading)
    {
        if (loadingIndicator != null) loadingIndicator.SetActive(isLoading);
        if (craftButton != null) craftButton.interactable = !isLoading;
    }

    public void DisplayResult(CraftResult result)
    {
        if (resultText != null)
            resultText.text = $"Результат: {result.ItemName}\nТир: {result.Tier}\nОписание: {result.Description}";
    }
}