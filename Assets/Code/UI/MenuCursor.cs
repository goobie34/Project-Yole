using UnityEngine;

public class MenuCursor : MonoBehaviour
{
    SimpleMouseHider mouseHider;

    private void Awake()
    {
        mouseHider = GameObject.Find("Systems(Clone)").GetComponentInChildren<SimpleMouseHider>();
    }

    private void OnEnable()
    {
        mouseHider.UnlockCursor();
        mouseHider.ShowCursor();
    }

    private void OnDisable()
    {
        mouseHider.LockCursor();
        mouseHider.HideCursor();
    }
}
