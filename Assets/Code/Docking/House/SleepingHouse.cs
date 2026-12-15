using System;
using UnityEngine;
using System.Collections;


public class SleepingHouse : MonoBehaviour
{
    public BaseHouse _house;

    public double days = 0;

    public float duration = 5f;

    public void Start()
    {
        if( _house == null )
            _house = GetComponent<BaseHouse>();

        _house.EVENT_EnterHouse.AddListener(OnEnterHouse);
    }

    private void OnEnterHouse()
    {
        if (!DoSleep())
        {
            _house?.ExitHouse();
        }
    }

    private bool DoSleep()
    {
        if (TimeServiceLocator.Instance == null)
            return false;

        if (!TimeServiceLocator.Instance.TryGet(out var service))
            return false;

        var targetTime = service.GetCurrentGameTime();

        targetTime = service.GetTime_NextMorning(targetTime) + TimeSpan.FromDays(days);

        StartCoroutine(AwaitTimeWarp(service.WarpGameTimeTo(targetTime, duration)));

        return true;

    }

    private IEnumerator AwaitTimeWarp(Coroutine timewarp)
    {
        yield return timewarp;

        yield return new WaitForSeconds(0.5f);

        _house?.ExitHouse();
    }




}
