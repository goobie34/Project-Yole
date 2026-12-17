using UnityEngine;

public class HudGroupAnimator : MonoBehaviour
{
    public enum AnimationType
    {
        none, 
        alpha,
        scale,
        scale_x,
        scale_y,
        glide_upp,
        glide_down,
        glide_left,
        glide_right,
    }

    public HudBlockAnimator blockAnimator;
    public CanvasGroup group;

    public AnimationType openAnimation;
    public AnimationType closeAnimation;


    public AnimationCurve OpenAnimationCurve;
    public AnimationCurve CloseAnimationCurve;

    public float blocksRaycstTime = 0.1f;

    private Vector3 originPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(blockAnimator == null)
            blockAnimator = GetComponent<HudBlockAnimator>();

        if(group == null)
            group = GetComponentInChildren<CanvasGroup>();

        if (group != null)
            originPos = group.transform.position;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(blockAnimator == null) return;

        if(group == null) return;

        Animate(blockAnimator.animationAlphaValue, blockAnimator.targetOpen );
    }
    private float TransformTime(float time, bool targetState)
    {
        if (targetState)
        {
            return OpenAnimationCurve.Evaluate(time);
        }

        return 1 - CloseAnimationCurve.Evaluate(1 - time);
    }

    private void BlocksRaycast(float time, bool targetState)
    {
        group.blocksRaycasts = targetState ? 
            time > blocksRaycstTime :
            (1 - time) > blocksRaycstTime;

    }
    private void Animate(float time, bool targetState)
    {
        AnimationType type = targetState ? openAnimation : closeAnimation;

        BlocksRaycast(time, targetState);

        ResetAnimation();

        float transfomedTime = TransformTime(time, targetState);

        switch (type)
        {
            case AnimationType.alpha:
                AnimateTypeAlpha(transfomedTime);
                break;

            case AnimationType.scale:
                AnimateTypeScale(transfomedTime,Vector3.zero); 

                break;
            case AnimationType.scale_x:
                AnimateTypeScale(transfomedTime, Vector3.up);
                break;

            case AnimationType.scale_y:
                AnimateTypeScale(transfomedTime, Vector3.right);
                break;

            case AnimationType.glide_upp:
                AnimateTypeGlide(transfomedTime, Vector3.up);
                break;

            case AnimationType.glide_down:
                AnimateTypeGlide(transfomedTime, Vector3.down);
                break;

            case AnimationType.glide_left:
                AnimateTypeGlide(transfomedTime, Vector3.left);
                break;

            case AnimationType.glide_right:
                AnimateTypeGlide(transfomedTime, Vector3.right);
                break;


            default:
                AnimateTypeNone(targetState);
                break;

        }
    }

    private void ResetAnimation()
    {
        AnimateTypeAlpha(1);
        AnimateTypeScale(1, Vector3.one);
        AnimateTypeGlide(1, Vector3.one);
    }

    private void AnimateTypeNone(bool targetState)
    {
        group.alpha = targetState ? 1 : 0;
    }

    private void AnimateTypeAlpha(float time)
    {
        group.alpha = time;
    }

    private void AnimateTypeScale(float time, Vector3 vector)
    {
        group.transform.localScale = Vector3.LerpUnclamped(vector, Vector3.one, time);
    }

    private void AnimateTypeGlide(float time, Vector3 vector)
    {
        Vector3 offset = new Vector3(Camera.main.scaledPixelWidth * vector.x, Camera.main.scaledPixelHeight * vector.y, vector.z);

        group.transform.position = Vector3.LerpUnclamped(originPos + offset, originPos, time);
    }

}
