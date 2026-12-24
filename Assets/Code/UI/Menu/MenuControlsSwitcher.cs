using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class MenuControlsSwitcher : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject controlsMenu;
    [Header("Controls Options")]
    [SerializeField] private GameObject keyboardControls;
    [SerializeField] private GameObject gamepadControls;

    private bool usingController;
    private System.IDisposable inputListener;

    private void OnEnable()
    {
        inputListener = InputSystem.onAnyButtonPress
            .Call(OnInputDetected);
    }

    private void OnDisable()
    {
        inputListener?.Dispose();
    }

    private void OnInputDetected(InputControl control)
    {
        if (control.device is Gamepad)
        {
            usingController = true;
        }
        else if (control.device is Keyboard ||
                 control.device is Mouse)
        {
            usingController = false;
        }
        else
        {
            return;
        }
    }

    public void OpenControls()
    {
        mainMenu.SetActive(false);

        keyboardControls.SetActive(!usingController);
        gamepadControls.SetActive(usingController);

        controlsMenu.SetActive(true);
    }

    public void CloseControls()
    {
        controlsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }
}