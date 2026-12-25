using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class ControlsMenu : MonoBehaviour
{
    [Header("Menus")]
    [SerializeField] private GameObject mainMenu; // This is also pause menu on pause screen
    [SerializeField] private GameObject controlsMenu;
    [Header("Control Input Options")]
    [SerializeField] private GameObject keyboardControls;
    [SerializeField] private GameObject gamepadControls;
    [Header("Switch Boat and Island Controls")]
    [SerializeField] private GameObject gamepadBoatControls;
    [SerializeField] private GameObject gamepadIslandControls;
    [SerializeField] private GameObject keyboardBoatControls;
    [SerializeField] private GameObject keyboardIslandControls;
    [Header("First Selected Buttons")] // To make sure gamepad works between menus
    [SerializeField] private GameObject mainMenuFirstButton; // This is also pause menu on pause screen
    [SerializeField] private GameObject controlsMenuFirstButton;

    private bool usingController;
    private System.IDisposable inputListener;

    private void OnEnable()
    {
        inputListener = InputSystem.onAnyButtonPress.Call(OnInputDetected);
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

        controlsMenuFirstButton.SetActive(true);
        SelectButton(controlsMenuFirstButton);
    }

    public void SwitchGamepadControls()
    {
        if (gamepadIslandControls.activeSelf)
        {
            gamepadIslandControls.SetActive(false);
            gamepadBoatControls.SetActive(true);
        }
        else if (gamepadBoatControls.activeSelf)
        {
            gamepadBoatControls.SetActive(false);
            gamepadIslandControls.SetActive(true);
        }

        controlsMenuFirstButton.SetActive(true);
        SelectButton(controlsMenuFirstButton);
    }

    public void SwitchKeyboardControls()
    {
        if (keyboardIslandControls.activeSelf)
        {
            keyboardIslandControls.SetActive(false);
            keyboardBoatControls.SetActive(true);
        }
        else if (keyboardBoatControls.activeSelf)
        {
            keyboardBoatControls.SetActive(false);
            keyboardIslandControls.SetActive(true);
        }

        controlsMenuFirstButton.SetActive(true);
        SelectButton(controlsMenuFirstButton);
    }

    private void SelectButton(GameObject button)
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(button);
    }

    public void BackToMainMenu()
    {
        controlsMenu.SetActive(false);
        mainMenu.SetActive(true);

        mainMenuFirstButton.SetActive(true);
        SelectButton(mainMenuFirstButton);
    }
}