using UnityEngine;

public class DockStackController_Rework : MonoBehaviour
{
    public DockInventory inventory;
    public Interactable interactable;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (inventory == null)
            inventory = GetComponent<DockInventory>();

        if(interactable == null)
            interactable = GetComponent<Interactable>();

        interactable?.OnInteract?.AddListener(OnInteraction);

    }

    void OnEnable()
    {
        interactable?.OnInteract?.AddListener(OnInteraction);
    }
    void OnDisable()
    {
        interactable?.OnInteract?.RemoveListener(OnInteraction);
    }

    private void OnInteractionSelect()
    {

    }

    private void OnInteractionDeselect()
    {

    }

    private void OnInteraction()
    {
        var carryController = FindFirstObjectByType<PlayerCarryController>();
        if (carryController == null) return;

        


        if (carryController.IsCarrying)
        {
            var item = carryController.CarriedObject.GetComponent<ItemInstance>();

            inventory.PushItemToInventory(item.data, inventory.GetTopPosition(), inventory.transform.rotation, out var GO);

            

            Destroy(carryController.CarriedObject.gameObject);
        }
        else
        {
            

            if (!carryController.CanStartPickup())
                return;

            if (!inventory.PopItemFromInventory(out var item, out var pos))
                return;

            if (ItemFactoryServiceLocator.Instance == null)
                return;

            if (!ItemFactoryServiceLocator.Instance.TryGet(out var service))
                return;

            var GO = service.InstantiateLandItem(item, null);
             
            GO.transform.position = pos;

            carryController.TryPickup(GO);

        }
    }


    




}
