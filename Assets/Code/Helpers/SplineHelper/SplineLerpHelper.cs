using System.Security.Cryptography;
using UnityEngine;

public static class SplineLerpHelper
{
    public static Vector3 FourPointBezierLerp(Vector3 A, Vector3 B, Vector3 C, Vector3 D, float lerp)
    {
        
        
        return FourPointBezierLerp(ref A, ref B, ref C, ref D, lerp);
    }

    public static Vector3 FourPointBezierLerp(ref Vector3 A,ref Vector3 B,ref Vector3 C,ref Vector3 D, float lerp)
    {
        var AB = Vector3.LerpUnclamped(A, B, lerp);
        var BC = Vector3.LerpUnclamped(B, C, lerp);
        var CD = Vector3.LerpUnclamped(C, D, lerp);


        var ABC = Vector3.LerpUnclamped(AB, BC, lerp);
        var BCD = Vector3.LerpUnclamped(BC, CD, lerp);
        var ABCD = Vector3.LerpUnclamped(ABC, BCD, lerp);

        return ABCD;
    }


    public static void AdvancedFourPointBezierLerp(out Vector3 position, out Vector3 direction, Vector3 A, Vector3 B, Vector3 C, Vector3 D, float lerp, float directionSampleDist = 0.001f)
    {
        position = FourPointBezierLerp(ref A, ref B, ref C, ref D, lerp);

        var nextPos = FourPointBezierLerp(ref A, ref B, ref C, ref D, lerp + directionSampleDist);

        direction = (nextPos - position).normalized;

    }

    public static void AdvancedFourPointBezierLerp(out Vector3 position, out Vector3 direction, ref Vector3 A, ref Vector3 B, ref Vector3 C, ref Vector3 D, float lerp, float directionSampleDist = 0.001f)
    {
        position = FourPointBezierLerp(ref A, ref B, ref C, ref D, lerp);

        var nextPos = FourPointBezierLerp(ref A, ref B, ref C, ref D, lerp + directionSampleDist);

        direction = (nextPos - position).normalized;

    }


}
