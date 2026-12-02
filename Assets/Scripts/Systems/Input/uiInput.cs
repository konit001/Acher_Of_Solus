using UnityEngine;
using UnityEngine.InputSystem;

namespace UI.Input
{
public class uiInput : MonoBehaviour
{
    public static uiInput instance;
    public InputActionAsset inputSystem;
    public bool EscapeInput;
    public bool MapUiInput;
    public bool OpenMenuInput;
    public bool NextInput;
    public bool PreviousInput;
    private InputAction _escapeAction;
    private InputAction _mapUiAction;
    private InputAction _OpenMenu;
    private InputAction _NextAction;
    private InputAction _PreviousAction;

    public void Awake()
    {
        instance = this;
        var uiInput = inputSystem.FindActionMap("UI");
        setupUiInputSystem(uiInput);
    }
    public void Update()
    {
        updateUiInputSystem();
    }
    public void setupUiInputSystem(InputActionMap ui)
    {
        _escapeAction = ui.FindAction("ESC");
        _mapUiAction = ui.FindAction("Map");
        _OpenMenu = ui.FindAction("OpenMenu");
        _NextAction = ui.FindAction("Next");
        _PreviousAction = ui.FindAction("Previous");
    }
    public void updateUiInputSystem()
    {
        EscapeInput = _escapeAction.WasPressedThisFrame();
        MapUiInput = _mapUiAction.WasPressedThisFrame();
        OpenMenuInput = _OpenMenu.WasPressedThisFrame();
        NextInput = _NextAction.WasPressedThisFrame();
        PreviousInput = _PreviousAction.WasPressedThisFrame();
    }

    private void OnEnable() => inputSystem.Enable();
    private void OnDisable() => inputSystem.Disable();

}
}
