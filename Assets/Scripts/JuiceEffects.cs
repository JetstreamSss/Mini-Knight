using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public sealed class JuiceEffects : MonoBehaviour
{
    private const float StopDuration = 0.05f;
    private const float ShakeDuration = 0.15f;
    private const float FlashDuration = 0.10f;

    private static JuiceEffects instance;
    private static bool effectsOn;

    private readonly Dictionary<SpriteRenderer, (Material original, float deadline)> activeFlashes = new();
    private readonly List<SpriteRenderer> finishedFlashes = new();

    private Camera worldCamera;
    private UniversalAdditionalCameraData cameraData;
    private bool originalPostProcessing;
    private Volume volume;
    private VolumeProfile profile;
    private ParticleSystem particles;
    private Material particleMaterial;
    private Material flashMaterial;
    private Vector3 shakeOffset;
    private float shakeUntil;
    private float stopUntil;
    private float scaleBeforeStop;
    private bool ownsHitStop;
    private float fpsElapsed;
    private int fpsFrames;
    private string hud;
    private GUIStyle hudStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Register()
    {
        effectsOn = true;
        if (Application.isMobilePlatform)
            Application.targetFrameRate = 60;

        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name is not ("SampleScene" or "level2" or "level3"))
            return;

        var host = new GameObject(nameof(JuiceEffects));
        SceneManager.MoveGameObjectToScene(host, scene);
        instance = host.AddComponent<JuiceEffects>();
        instance.Initialize();
    }

    private void Initialize()
    {
        worldCamera = Camera.main;
        if (worldCamera != null)
        {
            cameraData = worldCamera.GetUniversalAdditionalCameraData();
            originalPostProcessing = cameraData.renderPostProcessing;
        }

        var shader = Resources.Load<Shader>("HitFlash");
        if (shader != null && shader.isSupported)
            flashMaterial = new Material(shader);
        else
            Debug.LogWarning("The HitFlash Shader Graph is missing or unsupported.");

        CreateParticles();
        CreateVolume();
        ApplyEffectsState();
        UpdateHud(0);
    }

    private void CreateVolume()
    {
        profile = ScriptableObject.CreateInstance<VolumeProfile>();

        Bloom bloom = profile.Add<Bloom>();
        bloom.threshold.Override(0.9f);
        bloom.intensity.Override(0.23f);
        bloom.scatter.Override(0.55f);
        bloom.highQualityFiltering.Override(false);
        bloom.maxIterations.Override(4);

        ColorAdjustments color = profile.Add<ColorAdjustments>();
        color.contrast.Override(5f);
        color.saturation.Override(4f);

        Vignette vignette = profile.Add<Vignette>();
        vignette.intensity.Override(0.13f);
        vignette.smoothness.Override(0.45f);

        // Register the Volume on a layer the camera actually samples.
        var volumeObject = new GameObject("Juice Global Volume");
        volumeObject.transform.SetParent(transform, false);
        if (cameraData != null && cameraData.volumeLayerMask.value != 0)
        {
            for (int layer = 0; layer < 32; layer++)
            {
                if ((cameraData.volumeLayerMask.value & (1 << layer)) == 0)
                    continue;

                volumeObject.layer = layer;
                break;
            }
        }

        volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.sharedProfile = profile;
    }

    private void CreateParticles()
    {
        var emitter = new GameObject("Juice Bursts");
        emitter.transform.SetParent(transform, false);
        particles = emitter.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = particles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.useUnscaledTime = true;
        main.maxParticles = 112;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.gravityModifier = 0.48f;

        var emission = particles.emission;
        emission.enabled = false;
        var shape = particles.shape;
        shape.enabled = false;

        var fade = particles.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.35f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;

        var renderer = emitter.GetComponent<ParticleSystemRenderer>();
        renderer.sortingOrder = 12;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        // Solid pixels need only vertex color and alpha, with no texture samples.
        Shader shader = Resources.Load<Shader>("JuiceParticles");
        if (shader != null && shader.isSupported)
        {
            particleMaterial = new Material(shader);
            renderer.sharedMaterial = particleMaterial;
        }
    }

    private void Update()
    {
        float now = Time.unscaledTime;
        if (ownsHitStop && now >= stopUntil)
            EndOwnedHitStop();

        if (Keyboard.current?.f8Key.wasPressedThisFrame == true)
        {
            effectsOn = !effectsOn;
            ApplyEffectsState();
        }

        UpdateFlashes(now);
        fpsElapsed += Time.unscaledDeltaTime;
        fpsFrames++;
        if (fpsElapsed >= 0.5f)
        {
            UpdateHud(fpsFrames / fpsElapsed);
            fpsElapsed = 0f;
            fpsFrames = 0;
        }
    }

    private void LateUpdate()
    {
        if (worldCamera == null)
            return;

        RemoveShake();
        float remaining = shakeUntil - Time.unscaledTime;
        if (remaining <= 0f)
            return;

        float strength = remaining / ShakeDuration * 0.095f;
        float phase = remaining * 155f;
        shakeOffset = new Vector3(Mathf.Sin(phase), Mathf.Cos(phase * 1.33f) * 0.55f) * strength;
        worldCamera.transform.localPosition += shakeOffset;
    }

    private void RemoveShake()
    {
        if (worldCamera != null)
            worldCamera.transform.localPosition -= shakeOffset;

        shakeOffset = Vector3.zero;
    }

    private void UpdateHud(float fps)
    {
        string state = effectsOn ? "ON" : "OFF";
        hud = fps > 0 ? $"FPS {fps:0.0}   |   FX {state}" : $"FPS …   |   FX {state}";
        if (!Application.isMobilePlatform)
            hud += "   [F8]";
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
            return;

        if (hudStyle == null)
        {
            hudStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
        }

        hudStyle.fontSize = Mathf.Max(14, Mathf.RoundToInt(Screen.height * 0.030f));
        Vector2 size = hudStyle.CalcSize(new GUIContent(hud)) + new Vector2(18f, 8f);
        Rect safe = Screen.safeArea;
        float top = Screen.height - safe.yMin - size.y - 8f;
        GUI.Box(new Rect(safe.center.x - size.x * 0.5f, top, size.x, size.y), hud, hudStyle);
    }

    private void ApplyEffectsState()
    {
        volume.enabled = effectsOn;
        if (cameraData != null)
            cameraData.renderPostProcessing = effectsOn;

        if (effectsOn)
            return;

        EndOwnedHitStop();
        ResetFlashes();
        shakeUntil = 0f;
        RemoveShake();
        particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    public static void Impact(Component target, bool strong, bool flash)
    {
        if (!effectsOn || instance == null)
            return;

        SpriteRenderer sprite = target.GetComponentInChildren<SpriteRenderer>();
        Vector3 point = sprite != null ? sprite.bounds.center : target.transform.position;
        Color color = strong ? new Color(1f, 0.79f, 0.40f) : new Color(1f, 0.44f, 0.49f);
        instance.Burst(point, color, strong ? 11 : 7, 3.2f, 0.27f, 0.11f, 0.7f);
        if (flash && sprite != null)
            instance.Flash(sprite);

        if (strong)
            instance.StrongHit();
    }

    public static void Death(Vector3 point)
    {
        if (effectsOn && instance != null)
            instance.Burst(point, new Color(0.80f, 0.60f, 1f), 18, 3.6f, 0.43f, 0.13f, 1.5f);
    }

    public static void Pickup(Vector3 point)
    {
        if (effectsOn && instance != null)
            instance.Burst(point, new Color(1f, 0.82f, 0.30f), 9, 1.9f, 0.37f, 0.095f, 1.8f);
    }

    public static void Land(Vector3 point)
    {
        if (effectsOn && instance != null)
            instance.Burst(point, new Color(0.81f, 0.72f, 0.61f, 0.72f), 7, 1.5f, 0.25f, 0.14f, 0.9f, true);
    }

    public static void Win(Vector3 point)
    {
        if (!effectsOn || instance == null)
            return;

        instance.Burst(point, new Color(1f, 0.89f, 0.45f), 24, 4.6f, 0.65f, 0.14f, 3.0f);
        instance.Burst(point, new Color(0.48f, 1f, 0.83f), 16, 3.2f, 0.60f, 0.10f, 2.5f);
    }

    public static bool HasEffects => effectsOn && instance != null;

    public static void EndHitStop()
    {
        if (instance != null)
            instance.EndOwnedHitStop();
    }

    private void Burst(Vector3 point, Color color, int count, float speed, float life,
        float size, float lift, bool dust = false)
    {
        if (!particles.isPlaying)
            particles.Play(false);

        point.z = 0f;
        var spark = new ParticleSystem.EmitParams { position = point, startColor = color };
        for (int i = 0; i < count; i++)
        {
            Vector2 direction = Random.insideUnitCircle;
            spark.velocity = new Vector3(direction.x * speed,
                (dust ? Mathf.Abs(direction.y) * 0.2f : direction.y) * speed + lift, 0f);
            spark.startLifetime = Random.Range(life * 0.65f, life);
            spark.startSize = Random.Range(size * 0.45f, size);
            spark.rotation = Random.Range(0f, 180f);
            particles.Emit(spark, 1);
        }
    }

    private void Flash(SpriteRenderer sprite)
    {
        if (flashMaterial == null)
            return;

        Material original = activeFlashes.TryGetValue(sprite, out var previous)
            ? previous.original
            : sprite.sharedMaterial;

        sprite.sharedMaterial = flashMaterial;
        activeFlashes[sprite] = (original, Time.unscaledTime + FlashDuration);
    }

    private void UpdateFlashes(float now)
    {
        finishedFlashes.Clear();
        foreach (var flash in activeFlashes)
        {
            if (flash.Key == null || now >= flash.Value.deadline)
                finishedFlashes.Add(flash.Key);
        }

        foreach (SpriteRenderer sprite in finishedFlashes)
        {
            if (sprite != null)
                sprite.sharedMaterial = activeFlashes[sprite].original;

            activeFlashes.Remove(sprite);
        }
    }

    private void ResetFlashes()
    {
        foreach (var entry in activeFlashes)
        {
            if (entry.Key != null)
                entry.Key.sharedMaterial = entry.Value.original;
        }

        activeFlashes.Clear();
    }

    private void StrongHit()
    {
        shakeUntil = Time.unscaledTime + ShakeDuration;
        if (ownsHitStop || Time.timeScale <= 0f)
            return;

        scaleBeforeStop = Time.timeScale;
        stopUntil = Time.unscaledTime + StopDuration;
        ownsHitStop = true;
        Time.timeScale = 0f;
    }

    private void EndOwnedHitStop()
    {
        if (!ownsHitStop)
            return;

        ownsHitStop = false;
        if (Time.timeScale == 0f)
            Time.timeScale = scaleBeforeStop;
    }

    private void OnDisable()
    {
        EndOwnedHitStop();
        ResetFlashes();
        RemoveShake();
        if (cameraData != null)
            cameraData.renderPostProcessing = originalPostProcessing;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;

        if (profile != null)
        {
            foreach (VolumeComponent component in profile.components)
                Destroy(component);

            Destroy(profile);
        }

        Destroy(flashMaterial);
        Destroy(particleMaterial);
    }
}
