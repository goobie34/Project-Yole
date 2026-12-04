using UnityEngine;

public class WindServiceLocator : ServiceLocator<IWindService>
{

    


}



public interface IWindService
{
    public void EvaluateWind(Vector3 worldPos, out Vector3 windDirection, out float windMagnitude);
}