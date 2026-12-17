using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Rendering.GPUSort;
public class GameStateHud : MonoBehaviour
{
    public HudBlockControler hudBlock;

    public List<string> validStates;

    private HashSet<string> _validStates = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


    }

    private void OnEnable()
    {
        if(hudBlock == null)
            hudBlock = GetComponent<HudBlockControler>();

        foreach (var state in validStates)
        {
            _validStates.Add(state);
        }

        ToggleSubscribeToService(true);
    }

    private void OnDisable()
    {
        ToggleSubscribeToService(false);
    }

    private void ToggleSubscribeToService(bool toggle)
    {
        if (GameStatesLocator.Instance == null)
            return;

        if(!GameStatesLocator.Instance.TryGet(out var service))
            return;

        if (toggle)
            service.GetStateChangeEvent()?.AddListener(OnStateChange);
        else
            service.GetStateChangeEvent()?.RemoveListener(OnStateChange);

        if(toggle)
            CheckState(service.GetCurrentState());

    }

    private void OnStateChange(GameStateChangeData args)
    {
        CheckState(args.nextState);
    }

    private void CheckState(string state)
    {
        bool valid = _validStates.Contains(state);

        
        if(hudBlock == null)
            return;

        if(valid)
            hudBlock.OpenHudBlock();
        else
            hudBlock.CloseHudBlock();

    }



}
