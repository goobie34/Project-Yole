using UnityEngine;
using UnityEngine.Events;


public class BaseHouse : MonoBehaviour
{
    public UnityEvent EVENT_EnterHouse = new();
    public UnityEvent EVENT_ExitHouse = new();

    public Transform PlayerSpawnDest;

    public void Start()
    {
        if(PlayerSpawnDest == null)
            PlayerSpawnDest = transform;
    }

    public void EnterHouse()
    {
        if (PlayerManagerServiceLocator.Instance == null)
            return;
        if (!PlayerManagerServiceLocator.Instance.TryGet(out var service))
            return;

        service.SetIslandPlayer(null);

        EVENT_EnterHouse.Invoke();
    }

    public void ExitHouse()
    {

        if (PlayerManagerServiceLocator.Instance == null)
            return;
        if (!PlayerManagerServiceLocator.Instance.TryGet(out var service))
            return;

        var player = GameObject.Instantiate(service.GetIslandPlayerPrefab);
        player.transform.position = PlayerSpawnDest.position;
        player.transform.rotation = PlayerSpawnDest.rotation;
    }



}
