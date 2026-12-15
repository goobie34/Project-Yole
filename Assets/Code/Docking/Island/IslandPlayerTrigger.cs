using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class IslandPlayerTrigger : MonoBehaviour
{
    public UnityEvent<GameObject> EVENT_OnPlayerEnter = new();
    public UnityEvent<GameObject> EVENT_OnPlayerExit = new();

    public Animator animator;

    private bool _isInside => isInside || insideStart;

    public bool isInside = false;

    public bool insideStart = false;

    public bool overrideEnabled = true;

    private bool visualsToggle = true;



    public float Threshold = 0.5f;

    public float VisualThreshold = 5;

    public bool allowHeldItem = false;

    private void Start()
    {
        OnNewPlayer();
    }

    private void OnPlayerEnter(GameObject player)
    {
        isInside = true;

        Debug.Log("Player Enter Object");

        EVENT_OnPlayerEnter?.Invoke(player);

    }

    private void OnPlayerExit(GameObject player)
    {

        isInside = false;

        if (insideStart)
        {
            insideStart = false;
            return;
        }


        

        Debug.Log("Player Exit Object");


        EVENT_OnPlayerExit?.Invoke(player);
    }

    private void OnNewPlayer()
    {
        insideStart = true;
    }



    private void FixedUpdate()
    {
        UpdateAnimator();

       

        if (PlayerManagerServiceLocator.Instance == null)
            return;

        if (!PlayerManagerServiceLocator.Instance.TryGet(out var service))
            return;

        var islandPlayer = service.GetIslandPlayer;

        if (islandPlayer == null || (!allowHeldItem && islandPlayer.GetComponent<PlayerCarryController>().IsCarrying))
        {
            ToggleVisuals(false);
            OnNewPlayer();
            return;
        }

        if (!overrideEnabled)
            return;


        float dist = Vector3.Distance(transform.position, islandPlayer.transform.position);

        ToggleVisuals(dist < VisualThreshold && !insideStart);


        if (_isInside)
        {
            if(dist > Threshold)
            {
                OnPlayerExit(islandPlayer);
            }
        }
        else
        {
            if (dist < Threshold)
            {
                OnPlayerEnter(islandPlayer);
            }
        }

    }


    


    private void ToggleVisuals(bool toggle)
    {
        if(visualsToggle == toggle) return;

        visualsToggle = toggle;

    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        animator?.SetBool("Enabled", visualsToggle && overrideEnabled);
    }




    private void OnTriggerEnter(Collider other)
    {
        return;

        var player = other.GetComponentInParent<PlayerIslandInstanceHandeler>();

        if (player == null)
            return;

        OnPlayerEnter(player.gameObject);

    }

    private void OnTriggerExit(Collider other)
    {
        return;
        var player = other.GetComponentInParent<PlayerIslandInstanceHandeler>();

        if (player == null)
            return;

        OnPlayerExit(player.gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, Threshold);
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, VisualThreshold);
    }
}
