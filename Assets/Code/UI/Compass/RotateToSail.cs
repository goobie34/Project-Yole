using UnityEngine;

public class RotateToSail : MonoBehaviour
{
    private Quaternion currentQ;
    public float speed = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerManagerServiceLocator.Instance == null)
            return;

        if (!PlayerManagerServiceLocator.Instance.TryGet(out var service))
            return;

        var boat = service.GetBoatPlayer;

        if (boat == null) return;

        var sail = boat.GetComponentInChildren<SailPhysics>();

        var target = Quaternion.LookRotation(sail.sailNormal, Vector3.up) * 
            Quaternion.Euler(0,90f,0);

        currentQ = Quaternion.SlerpUnclamped(currentQ, target, speed);

        transform.rotation = currentQ;

    }
}
