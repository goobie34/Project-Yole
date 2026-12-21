using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.Events;

public class SequencePlayer : MonoBehaviour
{
    public int stoneIndex;

    public UnityEvent OnCorrectInput = new UnityEvent();
    public UnityEvent OnWrongInput = new UnityEvent();
    public UnityEvent OnSequenceSelect = new UnityEvent();
    public UnityEvent OnSequenceDeselect = new UnityEvent();


    //### TEMPORARY AUDIO HANDLING ###
    EventReference fmodEvent;
    PARAMETER_ID fmodParameterID;
    
    //hardcoded values here to work around runestones not being prefabs
    string fmodEventPath = "event:/SFX/Puzzle/sfx_puzzle_runestone_interact";
    string fmodParameterName = "note";

    private void Awake()
    {   
        fmodEvent = RuntimeManager.PathToEventReference(fmodEventPath);
        fmodParameterID = AudioManager.GetParameterID(fmodEvent, fmodParameterName);
    }

    public void SequenceSelect()
    {
        OnSequenceSelect?.Invoke();
        AudioManager.PlayOneShotWithParameters(fmodEvent, transform.position, (fmodParameterID, stoneIndex));

        //Debug.Log("Stone index: " + stoneIndex);
    }

    public void SequenceDeselect()
    {
        OnSequenceDeselect?.Invoke();
    }

    public bool CheckInput(int index)
    {
        return index == stoneIndex; 
    }

    public void CorrectInput()
    {
        OnCorrectInput?.Invoke();
        AudioManager.PlayOneShotWithParameters(fmodEvent, transform.position, (fmodParameterID, stoneIndex));

        //Debug.Log("Correct input for stone index: " + stoneIndex);
    }

    public void WrongInput()
    {
        OnWrongInput?.Invoke();
        AudioManager.PlayOneShotWithParameters(fmodEvent, transform.position, (fmodParameterID, -1));

        //Debug.Log("Wrong input for stone index: " + stoneIndex);
    }
}
