using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public class SplineLerpTester : MonoBehaviour
{
    public Transform A, B, C, D;

    public float Lerp;

    public int debugSteps = 10;

    private void OnDrawGizmos()
    {
        if (A == null || B == null || C == null || D == null)
            return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(A.position, 0.04f);
        Gizmos.DrawSphere(B.position, 0.04f);
        Gizmos.DrawSphere(C.position, 0.04f);
        Gizmos.DrawSphere(D.position, 0.04f);

        Gizmos.color = Color.blue;



        for (int i = 0; i < debugSteps; i++)
        {
            float lerp = i / (float)debugSteps;

            SplineLerpHelper.AdvancedFourPointBezierLerp(out var pos, out var dir, A.position, B.position, C.position, D.position, lerp);

            Gizmos.DrawSphere(pos, 0.01f);
        }


        SplineLerpHelper.AdvancedFourPointBezierLerp(out var pos1, out var dir1, A.position, B.position, C.position, D.position, Lerp);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(pos1, 0.04f);

        Gizmos.color = Color.white;

    }
}
