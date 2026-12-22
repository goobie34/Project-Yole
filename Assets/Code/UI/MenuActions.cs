using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuActions : MonoBehaviour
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

    [SerializeField, HideInInspector]
    private string gameScenePath;

    public void StartGame()
    {
        SceneManager.LoadScene(gameScenePath);
    }
}
