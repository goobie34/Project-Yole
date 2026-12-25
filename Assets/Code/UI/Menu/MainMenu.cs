using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset gameScene;
    [Header("First Selected Buttons")] // To make sure gamepad works between menus
    [SerializeField] private GameObject mainMenuFirstButton;

    private void OnValidate()
    {
        gameScenePath = gameScene != null
            ? AssetDatabase.GetAssetPath(gameScene)
            : string.Empty;
    }
#endif

    [SerializeField, HideInInspector] private string gameScenePath;

    private void Awake()
    {
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(mainMenuFirstButton);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameScenePath);
    }

    public void ExitGame()
    {
    #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}
