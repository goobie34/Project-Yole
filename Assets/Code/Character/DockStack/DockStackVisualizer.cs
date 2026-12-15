using UnityEngine;

public class DockStackVisualizer : MonoBehaviour
{
    public Interactable interactable;

    public EffectMaterialInterface materialInterface;

    public DockInventory inventory;

    [ColorUsage(true, true)]
    public Color SelectTakeOutlineC;

    [ColorUsage(true, true)]
    public Color SelectAddOutlineC;

    private Color transparent;

    public OutlineColor current;

    public bool isInteracting;

    public bool addOrGrab;

    private PlayerCarryController playerCarryController;

    public enum OutlineColor
    {
        noInteraction,
        canAdd,
        cantAdd,
        canGrab,
        cantGrab,
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
   
        if (interactable == null)
            interactable = GetComponent<Interactable>();

        if(materialInterface == null)
            materialInterface = GetComponent<EffectMaterialInterface>();

        if(inventory == null)
            inventory = GetComponent<DockInventory>();

        interactable?.OnSelect?.AddListener(OnInteractionSelect);
        interactable?.OnDeselect?.AddListener(OnInteractionDeselect);

        transparent = new Color(0, 0, 0,0);

    }

    void OnEnable()
    {
        interactable?.OnSelect?.AddListener(OnInteractionSelect);
        interactable?.OnDeselect?.AddListener(OnInteractionDeselect);
    }
    void OnDisable()
    {
        interactable?.OnSelect?.RemoveListener(OnInteractionSelect);
        interactable?.OnDeselect?.RemoveListener(OnInteractionDeselect);
    }

    private void OnInteractionSelect()
    {
        playerCarryController = FindFirstObjectByType<PlayerCarryController>();
        isInteracting = true;
    }

    private void OnInteractionDeselect()
    {
        isInteracting = false;
    }

    private void FixedUpdate()
    {
        UpdateOutline();

        materialInterface.RecountChildren();

        switch (current)
        {
            case OutlineColor.canGrab:
                materialInterface.OutlineColor = SelectTakeOutlineC;
                break;

            case OutlineColor.canAdd:
                
                materialInterface.OutlineColor = SelectAddOutlineC;

                break;

            default:
                materialInterface.OutlineColor = transparent;
                break;
        }

    }

    private void UpdateOutline()
    {
        
        current = OutlineColor.noInteraction;

        if (playerCarryController == null)
            return;

        if (!isInteracting)
            return;

        addOrGrab = playerCarryController.IsCarrying;
  


        if (addOrGrab)
        {
            current = OutlineColor.cantAdd;

            if (!inventory.CanAddItemToInventory())
            {
                return;
            }
            
            current = OutlineColor.canAdd;

        }
        else
        {
            current = OutlineColor.cantGrab;

            if (!playerCarryController.CanStartPickup())
                return;

            if (!inventory.CanRemoveItemFromInventory())
            {
                return;
            }

            current = OutlineColor.canGrab;
        }
    }

    private void SetColor(Color color)
    {
        if(materialInterface == null)
            return;

        materialInterface.OutlineColor = color;
    }

    
    
}
