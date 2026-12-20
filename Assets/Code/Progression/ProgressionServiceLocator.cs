using UnityEngine;
using UnityEngine.Events;

public class ProgressionServiceLocator : ServiceLocator<IProgressionService>
{
    
}

public interface IProgressionService
{
    public UnityEvent<int> GetScoreChangeEvent();
    public void SetPoints(int points);
    public int GetCurrentPoints();

    public void IncrementPoints(int diff);



}

