using UnityEngine;

public class RotateToBoat : MonoBehaviour
{
    private Quaternion currentQ;
    public float speed = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (PlayerManagerServiceLocator.Instance == null)
            return;

        if(!PlayerManagerServiceLocator.Instance.TryGet(out var service))
            return;

        var boat = service.GetBoatPlayer;

        if (boat == null) return;

        var target = Quaternion.Euler(0, boat.transform.rotation.eulerAngles.y, 0);

        currentQ = Quaternion.LerpUnclamped(currentQ, target, speed);

        transform.rotation = currentQ;


    }
}
