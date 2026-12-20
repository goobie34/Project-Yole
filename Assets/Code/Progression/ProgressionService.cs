using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
public class ProgressionService : MonoBehaviour, IProgressionService, IProgessionThresholdService
{
    [Header("Theshold")]
    public int currentProgession;
    public List<ProgressionStepp> stepps;

    [Header("Score")]
    public int currentScoreCounter;

    private UnityEvent<int> Event_ScoreChange = new();
    private UnityEvent<ProgressionArgs> Event_Progression = new();

    private void Start()
    {
        ProgressionServiceLocator.Instance.Register(this);
        ProgessionThresholdsServiceLocator.Instance.Register(this);
    }

    private int CheckProgessionThreshold(int score)
    {
        for (int i = 1; i < stepps.Count; i++)
        {
            if(stepps[i].score == score)
                return i;

            if (stepps[i].score > score)
            {
                return i - 1;
            }
        }

        return stepps.Count - 1;
    }

    private void UpdateProgressionn()
    {
        int progession = CheckProgessionThreshold(currentScoreCounter);

        if (currentProgession == progession)
            return;

        currentProgession = progession;

        ProgressionArgs args = new ProgressionArgs()
        {
            currentScore = currentScoreCounter,
            parimiterRadius = stepps[currentProgession].radius,
            progessionIndex = currentProgession,
        };

        Debug.Log(args);

        Event_Progression.Invoke(args);

    }



    private void CheckScoreChange()
    {
        Event_ScoreChange?.Invoke(currentScoreCounter);
        UpdateProgressionn();
    }



    public UnityEvent<int> GetScoreChangeEvent() => Event_ScoreChange;



    public void SetPoints(int points)
    {
        currentScoreCounter = points;
        CheckScoreChange();

    }
    public int GetCurrentPoints() => currentScoreCounter;




    public void IncrementPoints(int diff)
    {
        currentScoreCounter += diff;
        CheckScoreChange();
    }

    public UnityEvent<ProgressionArgs> GetProgessionEvent() => Event_Progression;



    public int GetProgessionIndex()
    {
        return currentProgession;
    }

    public ProgressionStepp GetStepp(int index)
    {
        return stepps[index];
    }
}

    

