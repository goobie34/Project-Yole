using FMOD.Studio;
using FMODUnity;
using UnityEngine;

[RequireComponent(typeof(PlayerCarryController))]
[RequireComponent(typeof(CarryAnimationController))]
public class PlayerSoundController : MonoBehaviour
{
    [Header("FMOD")]
    [SerializeField] EventReference objectInteractEvent;
    [SerializeField] string objectInteractParameterName;
    PARAMETER_ID objectInteractParameterID;

    PlayerCarryController carryController;
    CarryAnimationController carryAnimation;

    bool wasCarrying = false;

    private void Awake()
    {
        carryController = GetComponent<PlayerCarryController>();
        carryAnimation = GetComponent<CarryAnimationController>();

        objectInteractParameterID = AudioManager.GetParameterID(objectInteractEvent, objectInteractParameterName);
    }
    private void Update()
    {
        if (carryController.IsCarrying && !wasCarrying)
        {
            AudioManager.PlayOneShotWithParameters(objectInteractEvent, transform.position, (objectInteractParameterID, 1));
        }
        else if (!carryController.IsCarrying && wasCarrying)
        {
            AudioManager.PlayOneShotWithParameters(objectInteractEvent, transform.position, (objectInteractParameterID, 0));
        }

        wasCarrying = carryController.IsCarrying;
    }


}
