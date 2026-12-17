using Unity.Cinemachine;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

public class HudBlockAnimator : MonoBehaviour
{
    public float accelerationTime = 0;

    public float animationAlphaValue;
    public bool targetOpen;

    public bool isAnimating => animationAlphaValue > h && animationAlphaValue < (1.0f - h);


    private readonly float h = 0.0001f;

    private void Start()
    {
    }

    private void OnEnable()
    {
        SubscribeToParent(true);
    }

    private void OnDisable()
    {
        SubscribeToParent(false);
    }

    private void SubscribeToParent(bool toggle)
    {
        var parent = GetComponentInParent<HudBlockControler>(true);

        if(parent == null)
            return;

        if (toggle)
            parent?.Event_ToggleOpen_Visuals?.AddListener(OnParentToggle);
        else
            parent?.Event_ToggleOpen_Visuals?.RemoveListener(OnParentToggle);

        targetOpen = parent.isOpen;
    }

    protected virtual void OnParentToggle(bool toggle)
    {
        targetOpen = toggle;

    }

    

    private void FixedUpdate()
    {
        animationAlphaValue = MoveToValue(
            animationAlphaValue, 
            targetOpen ? 0 : 1, targetOpen ? 1 : 0,
            accelerationTime, Time.unscaledDeltaTime);



        
    }

    private float MoveToValue(float current, float origin, float target, float duration, float deltaTime)
    {
        float currentFrac = (current - origin) / (target - origin);

        float timeFrac = currentFrac * duration;

        float nextTimeStep = timeFrac + deltaTime;

        float nextFrac = nextTimeStep / duration;

        return Mathf.Lerp(origin, target, nextFrac);
    }

    
}
