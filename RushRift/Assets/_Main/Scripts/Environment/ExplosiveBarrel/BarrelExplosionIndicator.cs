

using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(ExplosiveBarrel))]
public class BarrelExplosionIndicator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ExplosiveBarrel barrel;
    [SerializeField] private Material ringMaterial;

    [Header("Appearance")]
    [SerializeField]
    private Color idleColor =
        new Color(1f, 0.35f, 0.05f, 0.45f);

    [SerializeField]
    private Color warningColor =
        new Color(1f, 0.03f, 0.1f, 1f);

    [SerializeField] private float outerWidth = 0.12f;
    [SerializeField] private float pulseWidth = 0.18f;
    [SerializeField] private float groundOffset = 0.08f;

    [SerializeField, Range(24, 256)]
    private int segments = 96;

    [Header("Pulse Animation")]
    [SerializeField] private float idleDuration = 2f;
    [SerializeField] private float warningDuration = 0.35f;
    [SerializeField] private float minPulseRadius = 0.3f;

    [Header("Ground")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float raycastHeight = 3f;
    [SerializeField] private float raycastDistance = 15f;

    private LineRenderer outerRing;
    private LineRenderer pulseRing;

    private bool isWarning;
    private float warningEndTime;
    private float pulseStartTime;
    private void Start()
    {
        BeginWarning(5f);
    }

    private void Awake()
    {
        if (!barrel)
            barrel = GetComponent<ExplosiveBarrel>();

        outerRing = CreateRing("Outer_Range", outerWidth);
        pulseRing = CreateRing("Expanding_Pulse", pulseWidth);
    }

    private LineRenderer CreateRing(string name, float width)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(transform, false);

        LineRenderer lr = obj.AddComponent<LineRenderer>();

        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = segments;
        lr.widthMultiplier = width;
        lr.numCornerVertices = 4;

        lr.shadowCastingMode = ShadowCastingMode.Off;
        lr.receiveShadows = false;

        if (ringMaterial)
            lr.sharedMaterial = ringMaterial;

        return lr;
    }

    private void LateUpdate()
    {
        if (!barrel)
            return;

        if (isWarning && Time.time >= warningEndTime)
            isWarning = false;

        float radius = barrel.ExplosionRadius;
        Vector3 center = GetGroundCenter();

        // Fixed outer ring
        DrawCircle(outerRing, center, radius);

        // Expanding inner pulse
        float duration = isWarning
            ? warningDuration
            : idleDuration;

        duration = Mathf.Max(0.01f, duration);

        float progress = Mathf.Repeat(
            Time.time - pulseStartTime,
            duration
        ) / duration;

        float pulseRadius = Mathf.Lerp(
            minPulseRadius,
            radius,
            progress
        );

        DrawCircle(pulseRing, center, pulseRadius);

        // Colors
        Color baseColor = isWarning
            ? warningColor
            : idleColor;

        float glow = Mathf.Sin(Time.time *
            (isWarning ? 16f : 3f)) * 0.5f + 0.5f;

        Color outerColor = baseColor;
        outerColor.a *= Mathf.Lerp(0.7f, 1f, glow);

        outerRing.startColor = outerColor;
        outerRing.endColor = outerColor;

        // Pulse fades as it expands
        Color pulseColor = baseColor;
        pulseColor.a *= 1f - progress;

        pulseRing.startColor = pulseColor;
        pulseRing.endColor = pulseColor;

        pulseRing.widthMultiplier = pulseWidth *
            Mathf.Lerp(1.4f, 0.5f, progress);
    }

    private Vector3 GetGroundCenter()
    {
        Vector3 center = barrel.ExplosionOrigin;

        Vector3 rayStart =
            center + Vector3.up * raycastHeight;

        if (Physics.Raycast(
            rayStart,
            Vector3.down,
            out RaycastHit hit,
            raycastHeight + raycastDistance,
            groundMask,
            QueryTriggerInteraction.Ignore))
        {
            center.y = hit.point.y;
        }

        center.y += groundOffset;

        return center;
    }

    private void DrawCircle(
        LineRenderer lr,
        Vector3 center,
        float radius)
    {
        for (int i = 0; i < lr.positionCount; i++)
        {
            float angle =
                i * Mathf.PI * 2f / lr.positionCount;

            Vector3 position = center + new Vector3(
                Mathf.Cos(angle) * radius,
                0f,
                Mathf.Sin(angle) * radius
            );

            lr.SetPosition(i, position);
        }
    }

    public void BeginWarning(float duration)
    {
        Debug.Log(
            $"[BARREL] WARNING ACTIVATED - {duration}s",
            this
        );

        isWarning = true;
        warningEndTime = Time.time + Mathf.Max(0f, duration);
        pulseStartTime = Time.time;
    }
}
