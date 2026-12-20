using UnityEngine;

using System.Collections;
using static Unity.Burst.Intrinsics.X86;
using UnityEngine.SocialPlatforms.Impl;
using Unity.VisualScripting;


public class ItemCollector : MonoBehaviour
{

    [Header("Spline Properties")]

    public Transform destination;
    public AnimationCurve SpeedCurve;
    public AnimationCurve ScaleCurve;
    public float duration = 1;
    public Vector3 splinePointOffset;


    private string item_scoredata_tag = "score";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void OnPlayerEnterTrigger(GameObject player)
    {
        var item = GetItemFromPlayer(player);

        if (item == null)
            return;

        TryCollectItem(item, null);
    }


    private ItemInstance GetItemFromPlayer(GameObject player)
    {
        var carryer = player.GetComponentInChildren<PlayerCarryController>();

        if(carryer == null)
            return null;

        if(!carryer.IsCarrying) return null;

        return carryer.CarriedObject.GetComponent<ItemInstance>();
    }

  

    public bool TryCollectItem(ItemInstance item, Transform startPosition)
    {

        var itemData = item.data;

        if (!itemData.data.ContainsKey(item_scoredata_tag))
            return false;

        if (startPosition == null)
        {
            startPosition = item.transform.parent;
        }
        
        StartCoroutine(AnimateItemContainer(itemData, startPosition,
            item.transform.localPosition, item.transform.localScale));

        Destroy(item.gameObject);

        return true;
    }

    private IEnumerator AnimateItemContainer(BaseItemData item, Transform startTransform, Vector3 originOffset, Vector3 originScale) 
    {
        var visual = Instantiate(item.GetVisualsPrefabTemplate(), transform);
        visual.transform.localScale = originScale;
        visual.transform.localPosition = originOffset;

        yield return StartCoroutine( BezierLerpPath(
            visual.transform, 
            startTransform, destination,
            originOffset, originScale));

        Destroy(visual);
        ScoreItem(item);


    } 

    private IEnumerator BezierLerpPath(Transform lerpObject, Transform origin, Transform destination, Vector3 originOffset, Vector3 originScale)
    {

        lerpObject.transform.position = origin.position + originOffset;
        lerpObject.transform.localScale = originScale * ScaleCurve.Evaluate(SpeedCurve.Evaluate(0));

        float timer = 0;
        while (timer < duration)
        {
            var v = new Vector4(splinePointOffset.x, splinePointOffset.x, splinePointOffset.x, 1);

            Vector3 A = origin.position + originOffset;
            Vector3 B = origin.localToWorldMatrix * v;



            Vector3 C = destination.localToWorldMatrix * v;
            Vector3 D = destination.position;

            Debug.DrawLine(A, B, Color.yellow);
            Debug.DrawLine(D, C, Color.cyan);

            float lerp0 = timer / duration;
            float lerp = SpeedCurve.Evaluate(lerp0);

            SplineLerpHelper.AdvancedFourPointBezierLerp(
                out Vector3 position, out Vector3 direction,
                ref A, ref B, ref C, ref D, lerp0);

            float scale = ScaleCurve.Evaluate(lerp0);

            lerpObject.transform.position = position;

            lerpObject.transform.localScale = originScale * scale;

            yield return null;
            timer += Time.deltaTime;
        }

        lerpObject.transform.position = destination.position;
        lerpObject.transform.localScale = originScale * ScaleCurve.Evaluate(SpeedCurve.Evaluate(1));

        yield return null;
    }


    private void ScoreItem(BaseItemData item)
    {
        if (!item.data.TryGetValue(item_scoredata_tag, out var f_value))
            return;

        int value = Mathf.RoundToInt(f_value);

        Debug.Log($"Item Scored: {item.name}, gained value {value}");

        if (ProgressionServiceLocator.Instance == null) 
            return;

        if (!ProgressionServiceLocator.Instance.TryGet(out var service))
            return;

        service.IncrementPoints(value);
    }

}
