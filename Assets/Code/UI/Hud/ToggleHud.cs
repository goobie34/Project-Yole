using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleHud : MonoBehaviour
{
    public HudBlockControler blockControl;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(blockControl == null)
            blockControl = GetComponent<HudBlockControler>();
    }

    private void OnToggleHud(InputValue input)
    {
        if(!blockControl._isSetOpen)
            blockControl.OpenHudBlock();
        else 
            blockControl.CloseHudBlock();
    }


}
