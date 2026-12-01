using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(NavCharController))]
public class PlayerTeleportController : MonoBehaviour
{
    [Header("Player references")]
    [SerializeField]
    private NavCharController character;
    [SerializeField]
    private PlayerStateDriver stateDriver;
    [SerializeField]
    private PlayerCarryController carryController;

    [Header("Optional: the character's physical collider")]
    [SerializeField]
    private Collider activationCollider;

    [Header("Destination on NavMesh")]
    [Min(0.01f)]
    [SerializeField]
    private float navMeshSearchRadius = 0.75f;
    [Min(0f)]
    [SerializeField]
    private float maxVerticalSnapDistance = 0.5f;

    private void Awake()
    {
        if (character == null) character = GetComponent<NavCharController>();
        if (stateDriver == null) stateDriver = GetComponent<PlayerStateDriver>();
        if (carryController == null) carryController = GetComponent<PlayerCarryController>();
    }

    public bool CanTeleport
    {
        get
        {
            if (!isActiveAndEnabled || character == null || !character.isActiveAndEnabled) return false;
            if (carryController != null && carryController.IsDropping) return false;

            foreach (CarryAnimationController animation in GetComponentsInChildren<CarryAnimationController>(true))
                if (animation.IsAnimating) return false;
            return true;
        }
    }

    public bool AcceptsCollider(Collider candidate)
    {
        if (candidate == null || !isActiveAndEnabled) return false;
        if (activationCollider != null) return candidate == activationCollider;

        if (carryController != null && carryController.CarriedObject != null)
        {
            Transform carried = carryController.CarriedObject;
            if (candidate.transform == carried || candidate.transform.IsChildOf(carried)) return false;
        }
        return candidate.GetComponentInParent<PlayerTeleportController>() == this;
    }

    public bool TryTeleportTo(Transform destination)
    {
        if (destination == null || !CanTeleport) return false;
        Quaternion rotation = Quaternion.Euler(0f, destination.eulerAngles.y, 0f);
        if (!character.TryTeleportTo(destination.position, rotation, navMeshSearchRadius, maxVerticalSnapDistance)) return false;

        if (stateDriver != null)
        {
            stateDriver.SetMovementInput(Vector2.zero);
            if (stateDriver.ctx != null) stateDriver.ctx.dropPressed = false;
        }

        Physics.SyncTransforms();
        return true;
    }
}
