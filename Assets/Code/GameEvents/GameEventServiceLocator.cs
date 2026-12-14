using UnityEngine;
using UnityEngine.Events;

public class GameEventServiceLocator : ServiceLocator<IGameEventService>
{
    
}

public class GameEventArgs
{
    public string Event {  get; private set; }

    public Object Sender { get; private set; }

    private int _sendFrame;

    public int GetAge()
    {
        return Time.frameCount - _sendFrame;
    }

    public GameEventArgs(string @event, Object sender)
    {
        Event = @event;
        Sender = sender;
        _sendFrame = Time.frameCount;
    }

    public override string ToString()
    {
        return Event;
    }
}

public interface IGameEventService
{
    public void AddListener(UnityAction<GameEventArgs> call);

    public void RemoveListener(UnityAction<GameEventArgs> call);


    public void EnqueueEvent(GameEventArgs args);

    public void ClearEventQueue();
}

public static class GameEvents
{

    public static readonly string EVENT_EnterBoat       = "EVENT_EnterBoat";
    public static readonly string EVENT_EnterIsland     = "EVENT_EnterIsland";


}
