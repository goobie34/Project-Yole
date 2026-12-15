using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseItemData", menuName = "Scriptable Objects/BaseItemData")]
public class BaseItemData : ScriptableObject
{
    public BaseItemType type;

    public Dictionary<string, float> data;

    public GameObject GetVisualsPrefabTemplate()
    {
        return type.GetVisualsTemplate;
    }

}
