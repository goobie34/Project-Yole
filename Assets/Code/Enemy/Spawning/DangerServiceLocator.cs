using UnityEngine;

public class DangerServiceLocator : MonoBehaviour
{
    
}

public struct DangerData
{
    public float dangerLevel;

    public float depth;

    public float dayFraction;
}

public interface IDangerService
{
    public DangerData GetDangerLevel();

}