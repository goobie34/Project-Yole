using UnityEngine;
using UnityEngine.Events;

public class ProgessionThresholdsServiceLocator : ServiceLocator<IProgessionThresholdService>
{
    
}

public interface IProgessionThresholdService
{
    public UnityEvent<ProgressionArgs> GetProgessionEvent();

    public int GetProgessionIndex();

    public ProgressionStepp GetStepp(int index);
}

public struct ProgressionArgs
{
    public int progessionIndex;
    public int currentScore;
    public float parimiterRadius;
}

[System.Serializable]
public struct ProgressionStepp
{
    public int score;
    public float radius;
}
