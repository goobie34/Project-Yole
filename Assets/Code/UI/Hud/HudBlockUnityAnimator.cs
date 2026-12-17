using UnityEngine;

public class HudBlockUnityAnimator : MonoBehaviour
{
    public HudBlockControler blockControler;

    public Animator animator;

    public string animationBoolName = "Open";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(blockControler == null)
            blockControler = GetComponentInParent<HudBlockControler>();

        if(animator == null)
            animator = GetComponentInChildren<Animator>();
    }



    // Update is called once per frame
    void FixedUpdate()
    {
        animator?.SetBool("Open", blockControler.isOpen);
    }
}
