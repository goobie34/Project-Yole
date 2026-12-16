using System.Collections;
using UnityEngine;

public class SimpleWindService : MonoBehaviour, IWindService
{
    [SerializeField] private float _strength = 1f;

    [SerializeField] private float _parimiter_edge_max = 10f;
    [SerializeField] private float _parimiter_edge_min = 3f;


    [SerializeField] private float _parimiter_windStrength = 30f;

    public Vector3 windDirection => transform.forward;
    public float windStrength => _strength;

   


    private IEnumerator Start()
    {
        while(WindServiceLocator.Instance == null)
        {
            yield return new WaitForEndOfFrame();
        }

        WindServiceLocator.Instance?.Register(this);
    }

    private void OnDestroy()
    {
        WindServiceLocator.Instance?.DeregisterIfThis(this);

    }


    public void EvaluateWind(Vector3 worldPos, out Vector3 windDirection, out float windMagnitude)
    {
        windDirection = this.windDirection;
        windMagnitude = this.windStrength;

        GetParimiterWind(worldPos, out var edgeDirection, out var edgeMagnitude, out var lerp);

        windMagnitude = Mathf.Lerp(windMagnitude, edgeMagnitude, lerp);

        windDirection = Vector3.Slerp(windDirection, edgeDirection, lerp);

    }

    private void GetParimiterWind(Vector3 samplePos, out Vector3 windDirection, out float windMagnitude, out float lerp)
    {
        windDirection = Vector3.zero;
        windMagnitude = _parimiter_windStrength;
        lerp = 0f;

        if (PerimeterBoundsServiceLocator.Instance == null)
            return;

        if (!PerimeterBoundsServiceLocator.Instance.TryGet(out var service))
            return;


        var dist = service.GetDistanceToEdge(samplePos);

        lerp =  1 - Unity.Mathematics.math.smoothstep(_parimiter_edge_min, _parimiter_edge_max, dist);

        windDirection = service.GetClosestEdgeNormal(samplePos);

    }


    public void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;

        Gizmos.DrawRay(transform.position, windDirection * windStrength);
        Gizmos.DrawSphere(transform.position + windDirection * windStrength, 0.1f);

        Gizmos.color = Color.white;
    }
}
