using UnityEngine;
using System.Collections;

public class ParimiterProgressionUpdator : MonoBehaviour
{
    public float transitionTime = 10;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        for (int i = 0; i < 3; i++)
            yield return null;

        if (ProgessionThresholdsServiceLocator.Instance == null)
            yield break;

        if (!ProgessionThresholdsServiceLocator.Instance.TryGet(out var service))
            yield break;

        service.GetProgessionEvent().AddListener(OnProgession);

        var a =service.GetStepp(service.GetProgessionIndex());

        UpdateParimiter(a.radius);


    }

    private void OnProgession(ProgressionArgs args)
    {
        UpdateParimiter(args.parimiterRadius);
    }

    private void UpdateParimiter(float radius)
    {
        if (PerimeterBoundsServiceLocator.Instance == null)
            return;

        if (!PerimeterBoundsServiceLocator.Instance.TryGet(out var service))
            return;

        service.TransitionToRadius(radius, transitionTime);
    }
}
