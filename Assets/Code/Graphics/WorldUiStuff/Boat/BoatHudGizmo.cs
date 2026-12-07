using UnityEngine;

public class BoatHudGizmo : MonoBehaviour
{
    public SailRopeControler rope;

    public MeshRenderer ropeRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(rope == null )
            rope = GetComponentInParent<SailRopeControler>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ropeRenderer?.material.SetFloat("_LerpValue", 1 - rope.GetSailFrac());
    }
}
