using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameEventService : MonoBehaviour, IGameEventService
{
    private UnityEvent<GameEventArgs> _gameEvent;

    private Queue<GameEventArgs> _gameEventQueue;

    void Start()
    {
        GameEventServiceLocator.Instance.Register(this);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _gameEvent = new();
        _gameEventQueue = new Queue<GameEventArgs>();
    }

    private void OnDestroy()
    {
        _gameEvent.RemoveAllListeners();
        _gameEventQueue.Clear();
    }

    private void LateUpdate()
    {
        FlushQueue();
    }

    private void FlushQueue()
    {
        int count = _gameEventQueue.Count;

        for(int i = 0; i < count; i++)
        {
            if (_gameEventQueue.Count == 0)
                break;

            var e = _gameEventQueue.Dequeue();

            _gameEvent?.Invoke(e);
        }
    }

   

    public void AddListener(UnityAction<GameEventArgs> call)
    {
        _gameEvent.AddListener(call);
    }

    public void RemoveListener(UnityAction<GameEventArgs> call)
    {
        _gameEvent.RemoveListener(call);
    }


    public void EnqueueEvent(GameEventArgs args)
    {
        _gameEventQueue.Enqueue(args);
    }

    public void ClearEventQueue()
    {
        _gameEventQueue.Clear();
    }

}
