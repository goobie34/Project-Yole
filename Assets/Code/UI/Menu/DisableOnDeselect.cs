using UnityEngine;
using UnityEngine.EventSystems;

public class DisableOnDeselect : MonoBehaviour, IDeselectHandler
{
    public void OnDeselect(BaseEventData eventData)
    {
        gameObject.SetActive(false);
    }
}