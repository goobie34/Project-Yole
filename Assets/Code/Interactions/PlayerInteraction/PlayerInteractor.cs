using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private ObjectSelector objectSelector;

    public bool canInteract = true;
    public bool isDropHeld;

    [SerializeField] private float holdThreshold = 0.5f;
    public float dropPressTime;
    private bool isAiming;

    public bool IsAiming => isAiming;

    [SerializeField] private PlayerCarryController carryController;
    private Vector3 landingPosition;
    private bool isPlacementValid;

    [SerializeField] private float highestClimbableHeight = 1.5f;

    private void Start()
    {
        if (objectSelector == null)
        {
            objectSelector = gameObject.GetComponent<ObjectSelector>();
        }

        if (carryController == null)
            carryController = gameObject.GetComponent<PlayerCarryController>();

        canInteract = true;
    }

    private void Update()
    {
        if (!isDropHeld) return;

        if (carryController == null || !carryController.IsCarrying)
        {
            CancelAiming();
            return;
        }

        if (!isAiming && Time.time - dropPressTime >= holdThreshold)
        {
            isAiming = true;
            StartAiming();
        }

        if (isAiming)
        {
            UpdateTrajectory();
        }
    }

    private void CancelAiming()
    {
        isDropHeld = false;
        isAiming = false;
        isPlacementValid = false;
    }

    private void OnDisable()
    {
        CancelAiming();
    }

    private void OnInteract(InputValue input)
    {
        if (!input.isPressed || objectSelector == null || !canInteract) return;

        IInteractable selectedInteractable = objectSelector.SelectedInteractable;

        if (selectedInteractable != null)
        {
            selectedInteractable.Interact();
        }
    }

    private void OnJump(InputValue input)
    {
        if (!input.isPressed || objectSelector == null || !canInteract) return;

        IInteractable selectedInteractable = objectSelector.SelectedInteractable;

        if (selectedInteractable is Interactable interactable)
        {
            if (interactable.TryGetComponent<Climbable>(out var climbable))
            {
                if (climbable != null)
                {
                    Collider collider = climbable.GetComponent<Collider>();

                    if (collider == null) return;

                    float heightDif = collider.bounds.max.y - transform.position.y;

                    if (heightDif > highestClimbableHeight)
                        return;

                    Debug.Log(heightDif);

                    climbable.Climb();
                }
            }
        }
    }

    private void OnDrop(InputValue input)
    {
        if (carryController == null) return;

        if (!carryController.IsCarrying || carryController.IsDropping) return;

        if (input.isPressed)
        {
            if (isDropHeld) return;

            isDropHeld = true;
            dropPressTime = Time.time;
            return;
        }

        if (!isDropHeld) return;

        isDropHeld = false;

        if (Time.time - dropPressTime < holdThreshold)
        {
            TryDropObject();
        }
        else
        {
            if (!isAiming)
                StartAiming();

            UpdateTrajectory();
            ReleaseAimedDrop();
        }
    }

    private void StartAiming()
    {
        isAiming = true;
    }

    private void UpdateTrajectory()
    {
        isPlacementValid = carryController.TryGetAimedPosition(objectSelector.AimDirection, out landingPosition);
    }

    private void ReleaseAimedDrop()
    {
        if (isPlacementValid)
        {
            Vector3 dropPosition = landingPosition;
            dropPosition.y = transform.position.y;

            carryController.TryDropAtPosition(dropPosition);
        }

        isAiming = false;
        isPlacementValid = false;
    }

    private void TryDropObject()
    {
        if (objectSelector == null) return;

        IInteractable selectedInteractable = objectSelector.SelectedInteractable;

        PlayerCarryController controller = GetComponent<PlayerCarryController>();

        if (controller == null) return;

        if (selectedInteractable == null)
        {
            controller.TryDrop();
            return;
        }

        if (selectedInteractable is Interactable interactable)
        {
            if (interactable.TryGetComponent<Stackable>(out var stackable))
            {
                if (!controller.IsCarryingStackable()) return;

                controller.TryStack(stackable);
                return;
            }

            controller.TryDrop();
        }
    }
}
