using UnityEngine;

public class RotateToMainCam : MonoBehaviour
{
    private Quaternion currentRot;
    public float speed = 0.5f;

    public float maxClamp = 90f;
    public float minClamp = 0f;

    // Update is called once per frame
    void FixedUpdate()
    {
        currentRot = transform.rotation;
        var mainCam = Camera.main;



        var targetClamp = mainCam.transform.rotation;

        var y = targetClamp.eulerAngles.y;

       

        var x = targetClamp.eulerAngles.x;

        x = x % 360f;

        if (x >= 180)
            x = 360 - x;

        x = Mathf.Clamp(x, minClamp, maxClamp);

        targetClamp = Quaternion.Euler(x, y, targetClamp.eulerAngles.z); 



        currentRot = Quaternion.SlerpUnclamped(currentRot, targetClamp, speed);

        

        transform.rotation = currentRot;
    }
}
