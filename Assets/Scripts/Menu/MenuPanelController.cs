using UnityEngine;
using UI.Input;

public enum UiPanelType { Inventory, Equipment, Passive, Map, Tasks, Codex }

public class MenuPanelController : MonoBehaviour
{
    public static MenuPanelController instance;
    [SerializeField] private GameObject uiPanel;
    public bool IsPanelOpen { get; private set; }
    public UiPanelType? CurrentPanel { get; set; }
    [SerializeField] private UiPanelType lastPanel = UiPanelType.Inventory;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        uiPanel.SetActive(false);
    }
    void Update()
    {
        HandleInput();
    }
    public void HandleInput()
    {
        if (uiInput.instance.OpenMenuInput)
        {
            if (IsPanelOpen) CloseAll();
            else OpenPanel(lastPanel);
        }

        else if (uiInput.instance.MapUiInput) TogglePanel(UiPanelType.Map);
    }

    public void TogglePanel(UiPanelType panel)
    {
        if (IsPanelOpen && CurrentPanel == panel) CloseAll();
        else OpenPanel(panel);
    }

    public void OpenPanel(UiPanelType panel)
    {
        IsPanelOpen = true;
        CurrentPanel = panel;
        uiPanel.SetActive(true);
        Time.timeScale = 0;

        MenuBarController.instance.OpenPage((int)panel);
    }

    public void CloseAll()
    {
        IsPanelOpen = false;
        CurrentPanel = null;
        uiPanel.SetActive(false);
        Time.timeScale = 1;

        MenuBarController.instance?.CloseAll();
    }

    public void ToggleInventory() => TogglePanel(UiPanelType.Inventory);
}