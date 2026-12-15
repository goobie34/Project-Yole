using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DockInventory : MonoBehaviour
{
    public DockingManager dockingManager;

    public List<GameObject> inventory;

    public GameObject templateGameObject;

    public float heightDiff;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(dockingManager == null) dockingManager = GetComponentInParent<DockingManager>();

        dockingManager.EVENT_DockBoat.AddListener(OnEventDockBoat);
        dockingManager.EVENT_UndockBoat.AddListener(OnEventUndockBoat);

    }

    private void OnDestroy()
    {
        dockingManager?.EVENT_DockBoat.AddListener(OnEventDockBoat);
        dockingManager?.EVENT_UndockBoat.AddListener(OnEventUndockBoat);
    }

    private void OnEventDockBoat()
    {
        Clear();
        LoadInventory();
    }
    private void OnEventUndockBoat()
    {
        Clear();
    }

    private void LoadInventory()
    {
        Clear();

        if (InventoryServiceLocator.Instance == null)
            return;

        if (!InventoryServiceLocator.Instance.TryGet(out var service))
            return;

        var inventory = service.GetInventory();

        for(int i = 0; i < service.Count(); i++)
        {
            LoadItem(inventory[i]);
        }
    }

    private void LoadItem(BaseItemData item)
    {
        var newItemGO = CreateNewObject(item);

        Transform targetTransform = transform;

        float heightDiff = 0;

        if (inventory.Count != 0)
        {
            targetTransform = inventory[inventory.Count - 1].transform;
            heightDiff = this.heightDiff;

        }

        newItemGO.transform.position = targetTransform.position + Vector3.up * heightDiff;

        inventory.Add(newItemGO);


    }


    private GameObject CreateNewObject(BaseItemData item)
    {
        if (ItemFactoryServiceLocator.Instance == null)
            return null;

        if (!ItemFactoryServiceLocator.Instance.TryGet(out var service))
            return null;

        return service.InstantiateGenericItem(templateGameObject, item, transform).gameObject;
    }



    private void Clear()
    {
        foreach (GameObject go in inventory)
        {
            Destroy(go);
        }

        inventory.Clear();
    }

    private bool TryGetInventory(out IInventoryService inventory)
    {
        inventory = null;

        if (InventoryServiceLocator.Instance == null)
            return false;

        if (!InventoryServiceLocator.Instance.TryGet(out inventory))
            return false;

        return true;
    }


    public Transform GetTopTransform()
    {
        if(inventory == null || inventory.Count == 0) return transform;

        return inventory.Last().transform;
    }

    public Vector3 GetTopPosition()
    {
        if(inventory == null || inventory.Count == 0)
            return transform.position;

        return GetTopTransform().transform.position + Vector3.up * heightDiff;
    }


    public bool CanAddItemToInventory()
    {
        if (!TryGetInventory(out var inventory))
            return false;

        return inventory.Count() < inventory.MaxCapacity();
    }

    public bool CanRemoveItemFromInventory()
    {
        if (!TryGetInventory(out var inventory))
            return false;

        return inventory.Count() > 0;
    }

    public bool PushItemToInventory(BaseItemData item, Vector3 position, Quaternion rotation, out GameObject createdStackObject)
    {
        createdStackObject = null;

        if (!TryGetInventory(out var inventory))
            return false;

        var success = inventory.TryAddItem(item);

        if (!success)
            return false;

        createdStackObject = CreateNewObject(item);

        createdStackObject.transform.position = position;
        createdStackObject.transform.rotation = rotation;

        this.inventory.Add(createdStackObject);

        return true;
    }

    public bool PopItemFromInventory(out BaseItemData item, out Vector3 out_position)
    {
        item = null;

        out_position = Vector3.zero;

        if (!TryGetInventory(out var inventory))
            return false;

        var success = inventory.TryRemoveItem(out item);

        if(!success)
            return false;

        var last = this.inventory.Last();

        out_position = last.transform.position;

        this.inventory.RemoveAt(this.inventory.Count - 1);

        Destroy(last);

        

        return true;

    }
}
