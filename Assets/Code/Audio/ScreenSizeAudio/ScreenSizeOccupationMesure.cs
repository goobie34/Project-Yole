using UnityEngine;

public class ScreenSizeOccupationMesure : MonoBehaviour
{
    public Vector4[] bounds_clipspace;

    public Vector4 boundsMinMax;
    public Vector4 boundsClampMinMax;
    public float bounds_volume;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

       
       
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        GetBoundsWS(ref bounds_clipspace);
        GetBoundsScrS(ref bounds_clipspace);

        CalcScreenBounds();
    }

    private void GetBoundsWS(ref Vector4[] bounds)
    {
        if (bounds.Length != 8)
        {
            bounds = new Vector4[8];
        }

        bounds[0] = new Vector4(-1, -1, -1);
        bounds[1] = new Vector4( 1, -1, -1);
        bounds[2] = new Vector4( 1, -1,  1);
        bounds[3] = new Vector4(-1, -1,  1);

        bounds[4] = new Vector4(-1,  1, -1);
        bounds[5] = new Vector4( 1,  1, -1);
        bounds[6] = new Vector4( 1,  1,  1);
        bounds[7] = new Vector4(-1,  1,  1);

        for(int i = 0; i < 8; i++)
        {
            bounds[i] *= 0.5f;
            bounds[i].w = 1;
            bounds[i] = transform.localToWorldMatrix * bounds[i];
        }
    }

    private void GetBoundsScrS(ref Vector4[] bounds)
    {
        for(int i = 0; i < bounds.Length; i++)
        {
            bounds[i].w = 1;

            //bounds[i] = Vector3.ProjectOnPlane(bounds[i], Camera.main.transform.forward);
            //bounds[i] = Camera.main.worldToCameraMatrix * bounds[i];
            bounds[i] = Camera.main.WorldToViewportPoint(bounds[i]);
            //bounds[i].z = 0;

        }
    }

    private void CalcScreenBounds()
    {
        var first = bounds_clipspace[0];

        boundsMinMax = new Vector4(first.x, first.y, first.x, first.y);

        for (int i = 1; i < bounds_clipspace.Length; i++)
        {
            if (bounds_clipspace[i].x < boundsMinMax.x)
                boundsMinMax.x = bounds_clipspace[i].x;

            if (bounds_clipspace[i].y < boundsMinMax.y)
                boundsMinMax.y = bounds_clipspace[i].y;

            if (bounds_clipspace[i].x > boundsMinMax.z)
                boundsMinMax.z = bounds_clipspace[i].x;

            if (bounds_clipspace[i].y > boundsMinMax.w)
                boundsMinMax.w = bounds_clipspace[i].z;
        }



        boundsClampMinMax = new Vector4(Mathf.Clamp01(boundsMinMax.x), Mathf.Clamp01(boundsMinMax.y), Mathf.Clamp01(boundsMinMax.z), Mathf.Clamp01(boundsMinMax.w));

        bounds_volume = (boundsClampMinMax.z - boundsClampMinMax.x) * (boundsClampMinMax.w - boundsClampMinMax.y);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);

        Gizmos.matrix = Matrix4x4.identity;

        if (bounds_clipspace == null)
            return;
        Gizmos.color = Color.red;


        for (int i = 0;i < bounds_clipspace.Length; i++)
        {
            Gizmos.DrawSphere(bounds_clipspace[i], 0.01f);
        }
        Gizmos.color = Color.white;


    }
}
