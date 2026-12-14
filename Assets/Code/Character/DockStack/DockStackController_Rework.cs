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

        if (!carryController.CanStartPickup()) return;


        if (carryController.IsCarrying)
        {

        }
        else
        {

        }
    }

    

}
