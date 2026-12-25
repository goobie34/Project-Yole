using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private SceneAsset gameScene;

    private void OnValidate()
    {
        gameScenePath = gameScene != null
            ? AssetDatabase.GetAssetPath(gameScene)
            : string.Empty;
    }
#endif

    [SerializeField, HideInInspector] private string gameScenePath;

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
