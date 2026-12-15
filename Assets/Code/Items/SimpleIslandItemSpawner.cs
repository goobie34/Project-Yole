using UnityEngine;

public class SimpleIslandItemSpawner : MonoBehaviour
{
    public BaseItemType type;

    private BaseItemData createdData;

    public bool raycastToGroud = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        createdData = type.GenerateItem();

        SpawnItem();
    }

    public void SpawnItem()
    {
        if(ItemFactoryServiceLocator.Instance == null) return;

        if (!ItemFactoryServiceLocator.Instance.TryGet(out var service)) return;

        var hit = Physics.Raycast(transform.position, -Vector3.up, out var ray, 10);

        var creation = service.InstantiateLandItem(createdData, transform);

        creation.transform.position = transform.position;
        creation.transform.rotation = transform.rotation;

        if (hit && raycastToGroud)
        {
            creation.transform.position = ray.point;
        }

        
        
    }
}
