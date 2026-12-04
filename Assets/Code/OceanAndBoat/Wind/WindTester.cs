using UnityEngine;

public class WindTester : MonoBehaviour
{
    public Vector3 wind;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (WindServiceLocator.Instance == null) return;
        if (!WindServiceLocator.Instance.TryGet(out var service)) return;

        service.EvaluateWind(transform.position, out var windDirection, out var windMagnitude);

        wind = windDirection * windMagnitude;
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawRay(transform.position, wind);

        Gizmos.DrawWireSphere(transform.position, 0.1f);
    }
}
