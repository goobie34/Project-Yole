using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SphereCollider))]
public class TeleportPressurePlate : MonoBehaviour
{
    [Header("Link this plate to the other playe")]
    [SerializeField]
    private TeleportPressurePlate destinationPlate;
    [SerializeField]
    private Transform arrivalPoint;
    [Min(0.1f)]
    [SerializeField]
    private float standDuration = 3f;

    [Header("Optional moving visual")]
    [SerializeField]
    private Transform plateVisual;
    [Min(0f)]
    [SerializeField]
    private float moveDistance = 0.2f;
    [Min(0f)]
    [SerializeField]
    private float moveSpeed = 1f;

    private SphereCollider detectionArea;
    private Vector3 visualStartPosition;
    private readonly HashSet<PlayerTeleportController> playersHere = new();
    private readonly HashSet<PlayerTeleportController> blockedUntilExit = new();
    private readonly Dictionary<PlayerTeleportController, float> standTimes = new();
    private readonly List<PlayerTeleportController> cleanup = new();

    public bool IsOccupied => playersHere.Count > 0;
    public float ChargeProgress { get; private set; }
    private Transform Arrival => arrivalPoint != null ? arrivalPoint : transform;

    private void Awake()
    {
        detectionArea = GetComponent<SphereCollider>();
        detectionArea.isTrigger = true;
        if (plateVisual == transform)
        {
            Debug.LogWarning("TeleportPressurePlate: use a child for Plate Visual so the detection area stays still.", this);
            plateVisual = null;
        }
        if (plateVisual != null) visualStartPosition = plateVisual.localPosition;
    }

    private void Update()
    {
        ReadPlayersOnPlate();
        ResetPlayersWhoLeft();
        UpdateVisual();
        ChargeProgress = 0f;

        foreach (PlayerTeleportController player in playersHere)
        {
            if (player == null) continue;
            if (blockedUntilExit.Contains(player) || !player.CanTeleport)
            {
                standTimes[player] = 0f;
                continue;
            }

            standTimes.TryGetValue(player, out float elapsed);
            elapsed += Time.deltaTime;
            standTimes[player] = elapsed;
            ChargeProgress = Mathf.Max(ChargeProgress, Mathf.Clamp01(elapsed / Mathf.Max(0.1f, standDuration)));
            if (elapsed < Mathf.Max(0.1f, standDuration)) continue;

            standTimes[player] = 0f;
            if (destinationPlate == null || destinationPlate == this || !destinationPlate.isActiveAndEnabled || destinationPlate.detectionArea == null || !destinationPlate.detectionArea.enabled)
            {
                Debug.LogWarning("TeleportPressurePlate: assign another active Destination Plate with and enabled Box Collider", this);
                continue;
            }

            if (!player.TryTeleportTo(destinationPlate.Arrival)) continue;
            destinationPlate.BlockUntilPlayerLeaves(player);
            standTimes.Remove(player);
            ChargeProgress = 0f;
        }
    }

    private void ReadPlayersOnPlate()
    {
        playersHere.Clear();
        if (detectionArea == null || !detectionArea.enabled) return;

        Vector3 scale = transform.lossyScale;

        float largestScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
        float radius = detectionArea.radius * largestScale;
        Vector3 center = transform.TransformPoint(detectionArea.center);

        Physics.SyncTransforms();

        Collider[] hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide);

        foreach (Collider hit in hits)
        {
            PlayerTeleportController player = hit.GetComponentInParent<PlayerTeleportController>();

            if (player != null && player.AcceptsCollider(hit))
            {
                playersHere.Add(player);
            }
        }
    }

    private void ResetPlayersWhoLeft()
    {
        cleanup.Clear();
        cleanup.AddRange(standTimes.Keys);
        foreach (PlayerTeleportController player in cleanup)
        {
            if (player != null && playersHere.Contains(player)) continue;
            standTimes.Remove(player);
            blockedUntilExit.Remove(player);
        }
    }

    private void BlockUntilPlayerLeaves(PlayerTeleportController player)
    {
        blockedUntilExit.Add(player);
        standTimes[player] = 0f;
    }

    private void UpdateVisual()
    {
        if (plateVisual == null) return;
        Vector3 target = visualStartPosition + (IsOccupied ? Vector3.down * moveDistance : Vector3.zero);
        plateVisual.localPosition = Vector3.MoveTowards(plateVisual.localPosition, target, moveSpeed * Time.deltaTime);
    }

    private void OnDisable()
    {
        playersHere.Clear();
        standTimes.Clear();
        blockedUntilExit.Clear();
        ChargeProgress = 0f;
        if (plateVisual != null) plateVisual.localPosition = visualStartPosition;
    }
}
