using UnityEngine;
using System.Collections;


public class VortexWindService : MonoBehaviour, IWindService
{
    public float magnitude = 20;

    public float votexInLerp = 0.5f;

    private IEnumerator Start()
    {
        while (WindServiceLocator.Instance == null)
        {
            yield return new WaitForEndOfFrame();
        }

        WindServiceLocator.Instance?.Register(this);
    }


    public void EvaluateWind(Vector3 worldPos, out Vector3 windDirection, out float windMagnitude)
    {
        windDirection = Vector3.one;
        windMagnitude = magnitude;

        var pos = worldPos;

        pos.y = 0;

        if (TimeServiceLocator.Instance == null)
            return;
        if (!TimeServiceLocator.Instance.TryGet(out var service))
            return;

        var timeofday = service.GetCurrentGameDayFraction();

        if(timeofday > 0.5)
        {
            var vortx = CalculateVortex(pos);

            windDirection = Vector3.Slerp(vortx, -pos.normalized, votexInLerp);

        }
        else
        {

            var time = service.GetCurrentGameTime();

            windDirection = CalculateRandomDirection((float)time.TotalDays);
        }

    }

    private Vector3 CalculateVortex(Vector3 pos)
    {
        var q = Quaternion.LookRotation(pos, Vector3.up);

        q *= Quaternion.Euler(0, 90, 0);

        Vector3 direction = q * Vector3.forward;

        return direction;
    }

    private Vector3 CalculateRandomDirection(float time)
    {
        return Vector3.forward;

    }
}
