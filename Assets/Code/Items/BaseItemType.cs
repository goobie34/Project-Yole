using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemType", menuName = "Scriptable Objects/ItemType")]
public class BaseItemType : ScriptableObject
{
    public string ItemName;

    public List<StartingData> StartingItemData;

    [SerializeField]    
    private GameObject Visuals;
    public GameObject GetVisualsTemplate => Visuals;

    [Header("Overrides")]
    public GameObject overrideIslandObject;
    public GameObject overrideCaravanObject;
    public GameObject overrideFreeFloatObject;

    public virtual BaseItemData GenerateItem()
    {
        var item = ScriptableObject.CreateInstance<BaseItemData>();
        item.type = this;

        item.data = new();

        foreach (var initData in StartingItemData)
        {
            item.data.TryAdd(initData.name, initData.value);
        }

        return item;
    }

}

[System.Serializable]
public struct StartingData
{
    public string name;
    public float value;
}