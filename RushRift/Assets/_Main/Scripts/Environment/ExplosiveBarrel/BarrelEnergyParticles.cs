using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Creates small glowing energy particles around an explosive barrel at runtime.
/// Call BeginWarning(seconds) when the barrel begins its explosion countdown.
/// Compatible with Unity URP; no prefab or texture import required.
/// </summary>
[DisallowMultipleComponent]
public class BarrelEnergyParticles : MonoBehaviour
{
    [SerializeField]
    private Vector3 localCenter =
        new Vector3(0f, 0.55f, 0f);

    [SerializeField, Min(0.01f)]
    private float spawnRadius = 0.55f;

    [SerializeField, Min(0f)]
    private float idleParticlesPerSecond = 35f;

    [SerializeField]
    private Color idleColor =
        new Color(1f, 0.45f, 0.05f, 1f);

    [SerializeField, Min(0f)]
    private float idleSpeed = 0.45f;

    [SerializeField]
    private Vector2 idleSize =
        new Vector2(0.08f, 0.14f);

    [Header("Warning - 0.6 second overload")]
    [SerializeField, Min(0f)] private float warningParticlesPerSecond = 95f;
    [SerializeField] private Color warningColor = new Color(1f, 0.12f, 0.1f, 1f);
    [SerializeField, Min(0f)] private float warningSpeed = 1.6f;
    [SerializeField] private Vector2 warningSize = new Vector2(0.045f, 0.095f);
    [SerializeField, Range(0, 100)] private int warningStartBurst = 16;
    [SerializeField, Range(0, 100)] private int finalFlashBurst = 30;
    [SerializeField, Min(0f)] private float finalFlashLeadTime = 0.10f;

    private ParticleSystem particles;
    private Material runtimeMaterial;
    private Texture2D runtimeTexture;
    private bool warning;
    private bool finalBurstDone;
    private float warningEndTime;

    private void Awake()
    {
        CreateParticlesIfNeeded();
        SetIdle();
    }

    private void OnEnable()
    {
        if (particles != null && !particles.isPlaying)
            particles.Play();
    }

    private void Update()
    {
        if (!warning || particles == null)
            return;

        float remaining = warningEndTime - Time.time;
        if (!finalBurstDone && remaining <= finalFlashLeadTime && remaining > 0f)
        {
            finalBurstDone = true;
            EmitBurst(finalFlashBurst, Color.white, 0.07f, 2.5f);
        }

        if (remaining <= 0f)
            SetIdle(); // Only relevant when the barrel remains active.
    }

    public void BeginWarning(float duration)
    {
        if (duration <= 0f)
            return;

        CreateParticlesIfNeeded();
        warning = true;
        finalBurstDone = false;
        warningEndTime = Time.time + duration;

        var emission = particles.emission;
        emission.rateOverTime = warningParticlesPerSecond;

        var main = particles.main;
        main.startColor = warningColor;
        main.startSpeed = warningSpeed;
        main.startSize = new ParticleSystem.MinMaxCurve(
            Mathf.Max(0.001f, warningSize.x),
            Mathf.Max(warningSize.x, warningSize.y));

        if (!particles.isPlaying)
            particles.Play();

        EmitBurst(warningStartBurst, warningColor, 0.07f, warningSpeed);
    }

    private void SetIdle()
    {
        warning = false;
        if (particles == null) return;

        var emission = particles.emission;
        emission.rateOverTime = idleParticlesPerSecond;

        var main = particles.main;
        main.startColor = idleColor;
        main.startSpeed = idleSpeed;
        main.startSize = new ParticleSystem.MinMaxCurve(
            Mathf.Max(0.001f, idleSize.x),
            Mathf.Max(idleSize.x, idleSize.y));
    }

    private void EmitBurst(int count, Color color, float size, float speed)
    {
        if (count <= 0 || particles == null)
            return;

        for (int i = 0; i < count; i++)
        {
            Vector3 direction =
                (Vector3.up + Random.insideUnitSphere * 0.45f).normalized;

            var emit = new ParticleSystem.EmitParams
            {
                startColor = color,
                startSize = size,
                velocity = direction * speed,
                startLifetime = 0.3f
            };

            particles.Emit(emit, 1);
        }
    }

    private void CreateParticlesIfNeeded()
    {
        if (particles != null) return;

        GameObject obj = new GameObject("Barrel_EnergyParticles_Auto");
        obj.transform.SetParent(transform, false);
        obj.transform.localPosition = localCenter;

        particles = obj.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = particles.main;
        main.loop = true;
        main.duration = 1f;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.startLifetime =
     new ParticleSystem.MinMaxCurve(0.8f, 1.4f);
        main.maxParticles = 200;
        main.gravityModifier = 0f;

        var emission = particles.emission;
        emission.enabled = true;

        var shape = particles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = spawnRadius;

        var velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;

        // Los tres ejes usan Random Between Two Constants.
        velocity.x = new ParticleSystem.MinMaxCurve(-0.10f, 0.10f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.25f, 0.60f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.10f, 0.10f);

        var sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve taper = new AnimationCurve(
            new Keyframe(0f, 0.15f),
            new Keyframe(0.15f, 1f),
            new Keyframe(0.65f, 0.75f),
            new Keyframe(1f, 0f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, taper);

        var renderer = particles.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null)
        {
            Debug.LogWarning("BarrelEnergyParticles: No particle shader found. Assign a URP particle material manually.", this);
            return;
        }

        runtimeMaterial = new Material(shader) { name = "MAT_BarrelEnergy_Auto" };
        runtimeTexture = CreateSoftDotTexture();

        if (runtimeMaterial.HasProperty("_BaseMap"))
            runtimeMaterial.SetTexture("_BaseMap", runtimeTexture);
        if (runtimeMaterial.HasProperty("_MainTex"))
            runtimeMaterial.SetTexture("_MainTex", runtimeTexture);
        if (runtimeMaterial.HasProperty("_BaseColor"))
            runtimeMaterial.SetColor("_BaseColor", Color.white);
        if (runtimeMaterial.HasProperty("_Color"))
            runtimeMaterial.SetColor("_Color", Color.white);

        // The URP particle shader can blend soft particles over the scene.
        if (shader.name == "Universal Render Pipeline/Particles/Unlit")
        {
            if (runtimeMaterial.HasProperty("_Surface")) runtimeMaterial.SetFloat("_Surface", 1f);
            if (runtimeMaterial.HasProperty("_Blend")) runtimeMaterial.SetFloat("_Blend", 2f);
            if (runtimeMaterial.HasProperty("_SrcBlend")) runtimeMaterial.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (runtimeMaterial.HasProperty("_DstBlend")) runtimeMaterial.SetFloat("_DstBlend", (float)BlendMode.One);
            if (runtimeMaterial.HasProperty("_ZWrite")) runtimeMaterial.SetFloat("_ZWrite", 0f);
            runtimeMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            runtimeMaterial.renderQueue = (int)RenderQueue.Transparent;
            runtimeMaterial.SetOverrideTag("RenderType", "Transparent");
        }

        renderer.sharedMaterial = runtimeMaterial;
    }

    private static Texture2D CreateSoftDotTexture()
    {
        const int size = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "BarrelSoftDot_Auto",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx = (x + 0.5f - size * 0.5f) / (size * 0.5f);
            float dy = (y + 0.5f - size * 0.5f) / (size * 0.5f);
            float r2 = dx * dx + dy * dy;
            float alpha = Mathf.Clamp01(Mathf.Exp(-4.5f * r2) - 0.011f);
            pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
        }
        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    private void OnDestroy()
    {
        if (runtimeMaterial != null) Destroy(runtimeMaterial);
        if (runtimeTexture != null) Destroy(runtimeTexture);
    }
}
