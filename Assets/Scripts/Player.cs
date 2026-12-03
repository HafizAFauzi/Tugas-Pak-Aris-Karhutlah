using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Crosshair & Visuals")]
    [Tooltip("Crosshair object that tracks the mouse pointer")]
    public Transform crosshair;

    [Tooltip("Rifle visual transform that sways based on crosshair position")]
    public Transform rifle;

    [Tooltip("Temporary placeholder sprite (stick_metal) applied to the rifle at runtime")]
    public Sprite stickMetalSprite;

    [Tooltip("Muzzle flash GameObject shown briefly when firing")]
    public GameObject muzzleFlash;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip shootSound;

    [Header("Rifle Sway Settings")]
    [Tooltip("Maximum pixel offset range for rifle sway (Godot uses -100 to 100 on rifle.position)")]
    public Vector2 rifleSwayRange = new Vector2(1.2f, 0.8f);
    private Vector3 rifleInitialPosition;

    [Header("Rifle Rotation Settings")]
    [Tooltip("Angle offset in degrees to align the sprite's forward/up direction with the cursor (-90 for upward-pointing sprites)")]
    public float rifleAngleOffset = -90f;

    [Tooltip("Rotation speed in degrees per second (0 = instant tracking)")]
    public float rifleRotationSpeed = 0f;

    [Tooltip("Minimum Z rotation angle (tilting right) to prevent the bottom of the asset from showing")]
    public float minRotationAngle = -80f;

    [Tooltip("Maximum Z rotation angle (tilting left) to prevent the bottom of the asset from showing")]
    public float maxRotationAngle = 80f;

    [Header("Water Spray Particle Settings")]
    [Tooltip("Optional ParticleSystem reference; if null, one is created at runtime at the nozzle tip")]
    public ParticleSystem waterSprayParticles;

    [Tooltip("Extra local offset relative to the detected tip of the hose sprite")]
    public Vector3 waterNozzleOffset = Vector3.zero;

    [Tooltip("Base speed of the water spray particles")]
    public float waterSpraySpeed = 14f;

    [Tooltip("Number of water droplets emitted per second while holding left click")]
    public float waterEmissionRate = 120f;

    [Tooltip("Semprotkan air secara otomatis tanpa perlu klik kiri")]
    public bool autoSprayWater = true;

    [Tooltip("Sorting order for the water spray particles")]
    public int waterSortingOrder = 49;

    [Header("Water Collision & Splash Settings")]
    [Tooltip("Optional splash ParticleSystem; if null, one is created at runtime")]
    public ParticleSystem waterSplashParticles;

    [Tooltip("Number of splash droplets emitted per water particle collision")]
    public int splashParticlesPerHit = 5;

    [Tooltip("Extra sorting order offset for splash particles relative to waterSortingOrder")]
    public int splashSortingOrderOffset = 2;

    [Header("Raycast Settings")]
    public LayerMask targetLayer = ~0; // Detect all or specific Target layer

    [Header("Sensor Input Settings")]
    [Tooltip("Gunakan input rotasi dari sensor ADXL345 jika terhubung")]
    public bool useSensorInput = true;
    public ADXL345SerialInput sensorInput;

    private Camera mainCamera;
    private Material runtimeWaterMaterial;
    private Texture2D runtimeWaterTexture;
    private bool wasSpraying;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (sensorInput == null)
            sensorInput = GetComponent<ADXL345SerialInput>();

        if (muzzleFlash != null)
            muzzleFlash.SetActive(false);
    }

    private void Start()
    {
        mainCamera = Camera.main;

        if (rifle != null)
        {
            rifleInitialPosition = rifle.localPosition;
            ApplyPlaceholderSprite();
            SetupWaterParticleSystem();
            SetupWaterSplashSystem();
        }

        // Hide OS cursor like Godot Input.set_mouse_mode(Input.MOUSE_MODE_HIDDEN)
        Cursor.visible = false;
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            StopWaterSpray();
            if (!Cursor.visible)
                Cursor.visible = true;
            return;
        }

        UpdateCrosshairAndRifle();
        UpdateWaterSpray();
    }

    private void UpdateCrosshairAndRifle()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        Vector3 mouseScreenPos = Input.mousePosition;
        Vector3 mouseWorldPos = Vector3.zero;
        bool hasWorldPos = mainCamera != null;

        if (hasWorldPos)
        {
            // Calculate distance to camera so ScreenToWorldPoint maps accurately onto z = 0
            float dist = -mainCamera.transform.position.z;
            mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, dist));
            mouseWorldPos.z = 0f;

            // 1. Position Crosshair directly at mouse position in world space
            if (crosshair != null)
            {
                crosshair.position = mouseWorldPos;
            }
        }

        // 2. Rifle Sway & Dynamic Rotation (Sensor ADXL345 atau Mouse)
        if (rifle != null)
        {
            if (useSensorInput && sensorInput != null && sensorInput.IsConnected)
            {
                float norm01X = (sensorInput.NormalizedX + 1f) * 0.5f;
                float norm01Y = (sensorInput.NormalizedY + 1f) * 0.5f;

                float sensorOffsetX = Mathf.Lerp(-rifleSwayRange.x, rifleSwayRange.x, norm01X);
                float sensorOffsetY = Mathf.Lerp(-rifleSwayRange.y, rifleSwayRange.y, norm01Y);
                rifle.localPosition = rifleInitialPosition + new Vector3(sensorOffsetX, sensorOffsetY, 0f);

                if (crosshair != null && hasWorldPos)
                {
                    float dist = -mainCamera.transform.position.z;
                    Vector3 sensorScreenPos = new Vector3(norm01X * Screen.width, norm01Y * Screen.height, dist);
                    Vector3 sensorWorldPos = mainCamera.ScreenToWorldPoint(sensorScreenPos);
                    sensorWorldPos.z = 0f;
                    crosshair.position = sensorWorldPos;
                }

                float targetAngle = Mathf.Lerp(minRotationAngle, maxRotationAngle, norm01X);
                Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

                if (rifleRotationSpeed > 0f)
                {
                    rifle.rotation = Quaternion.RotateTowards(rifle.rotation, targetRotation, rifleRotationSpeed * Time.deltaTime);
                }
                else
                {
                    rifle.rotation = targetRotation;
                }
                return;
            }

            float normX = Mathf.Clamp01(mouseScreenPos.x / (float)Screen.width);
            float normY = Mathf.Clamp01(mouseScreenPos.y / (float)Screen.height);

            float offsetX = Mathf.Lerp(-rifleSwayRange.x, rifleSwayRange.x, normX);
            float offsetY = Mathf.Lerp(-rifleSwayRange.y, rifleSwayRange.y, normY);

            rifle.localPosition = rifleInitialPosition + new Vector3(offsetX, offsetY, 0f);

            if (hasWorldPos)
            {
                Vector2 direction = (Vector2)(mouseWorldPos - rifle.position);
                if (direction.sqrMagnitude > 0.0001f)
                {
                    float rawAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + rifleAngleOffset;
                    float normalizedAngle = Mathf.DeltaAngle(0f, rawAngle);
                    float clampedAngle = Mathf.Clamp(normalizedAngle, minRotationAngle, maxRotationAngle);
                    Quaternion targetRotation = Quaternion.Euler(0f, 0f, clampedAngle);

                    if (rifleRotationSpeed > 0f)
                    {
                        rifle.rotation = Quaternion.RotateTowards(rifle.rotation, targetRotation, rifleRotationSpeed * Time.deltaTime);
                    }
                    else
                    {
                        rifle.rotation = targetRotation;
                    }
                }
            }
        }
    }

    public void Shoot()
    {
        // Click-to-shoot target hit logic disabled; targets are eliminated solely by water spray particles.
    }

    private IEnumerator MuzzleFlashRoutine()
    {
        muzzleFlash.SetActive(true);
        yield return new WaitForSeconds(0.08f);
        muzzleFlash.SetActive(false);
    }

    private void ApplyPlaceholderSprite()
    {
        if (rifle == null)
            return;

        SpriteRenderer rifleRenderer = rifle.GetComponent<SpriteRenderer>();
        if (rifleRenderer == null)
            return;

#if UNITY_EDITOR
        if (stickMetalSprite == null)
        {
            stickMetalSprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Objects/stick_metal.png");
        }
#endif

        if (stickMetalSprite != null)
        {
            rifleRenderer.sprite = stickMetalSprite;
        }
    }

    private void SetupWaterParticleSystem()
    {
        if (rifle == null)
            return;

        Vector3 tipLocalPos = GetNozzleTipLocalPosition() + waterNozzleOffset;

        if (waterSprayParticles == null)
        {
            GameObject sprayObj = new GameObject("WaterSprayParticles");
            sprayObj.transform.SetParent(rifle, false);
            sprayObj.transform.localPosition = tipLocalPos;
            // Point ParticleSystem local +Z forward axis along rifle's local +Y (up/nozzle direction)
            sprayObj.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

            waterSprayParticles = sprayObj.AddComponent<ParticleSystem>();
            ConfigureWaterParticleSystem(waterSprayParticles);
        }
        else
        {
            if (waterSprayParticles.transform.parent != rifle)
                waterSprayParticles.transform.SetParent(rifle, false);

            waterSprayParticles.transform.localPosition = tipLocalPos;
            waterSprayParticles.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
            ConfigureWaterCollision(waterSprayParticles);
        }

        AttachCollisionRelay(waterSprayParticles);
    }

    private void SetupWaterSplashSystem()
    {
        if (waterSplashParticles == null)
        {
            GameObject splashObj = new GameObject("WaterSplashParticles");
            splashObj.transform.SetParent(transform, false);
            waterSplashParticles = splashObj.AddComponent<ParticleSystem>();
            ConfigureWaterSplashParticleSystem(waterSplashParticles);
        }
    }

    private void AttachCollisionRelay(ParticleSystem ps)
    {
        if (ps == null)
            return;

        WaterParticleCollisionRelay relay = ps.GetComponent<WaterParticleCollisionRelay>();
        if (relay == null)
            relay = ps.gameObject.AddComponent<WaterParticleCollisionRelay>();

        relay.Initialize(ps, TriggerWaterSplash);
    }

    private Vector3 GetNozzleTipLocalPosition()
    {
        if (rifle != null)
        {
            SpriteRenderer rifleRenderer = rifle.GetComponent<SpriteRenderer>();
            if (rifleRenderer != null && rifleRenderer.sprite != null)
            {
                Bounds spriteBounds = rifleRenderer.sprite.bounds;
                return new Vector3(spriteBounds.center.x, spriteBounds.max.y, 0f);
            }
        }

        // Fallback if sprite bounds are unavailable
        return new Vector3(0f, 0.96f, 0f);
    }

    private void ConfigureWaterParticleSystem(ParticleSystem ps)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.75f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(waterSpraySpeed * 0.85f, waterSpraySpeed * 1.15f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.26f);
        main.gravityModifier = 0.6f;
        main.maxParticles = 500;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.55f, 0.85f, 1f, 0.85f),
            new Color(0.88f, 0.97f, 1f, 0.95f)
        );

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = waterEmissionRate;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 6f;
        shape.radius = 0.04f;
        shape.rotation = Vector3.zero;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient fadeGradient = new Gradient();
        fadeGradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.75f, 0.93f, 1f), 0f),
                new GradientColorKey(new Color(0.45f, 0.82f, 1f), 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.9f, 0f),
                new GradientAlphaKey(0.7f, 0.6f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(fadeGradient);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.8f, 1f, 1.3f));

        ConfigureWaterCollision(ps);

        ParticleSystemRenderer psRenderer = ps.GetComponent<ParticleSystemRenderer>();
        if (psRenderer != null)
        {
            psRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            psRenderer.lengthScale = 1.2f;
            psRenderer.velocityScale = 0.045f;
            psRenderer.sortingOrder = waterSortingOrder;
            psRenderer.material = GetOrCreateWaterMaterial();
        }
    }

    private void ConfigureWaterCollision(ParticleSystem ps)
    {
        var collision = ps.collision;
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision2D;
        collision.collidesWith = targetLayer;
        collision.quality = ParticleSystemCollisionQuality.High;
        collision.lifetimeLoss = 1f; // Stop and remove droplet immediately on target impact
        collision.bounce = 0f;
        collision.dampen = 1f;
        collision.radiusScale = 0.5f;
        collision.sendCollisionMessages = true;
    }

    private void ConfigureWaterSplashParticleSystem(ParticleSystem ps)
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.35f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5.5f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
        main.gravityModifier = 1.2f;
        main.maxParticles = 300;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.75f, 0.95f, 1f, 0.9f),
            new Color(1f, 1f, 1f, 0.95f)
        );

        var emission = ps.emission;
        emission.enabled = false;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 65f;
        shape.radius = 0.04f;
        shape.rotation = Vector3.zero;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient splashFade = new Gradient();
        splashFade.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.85f, 0.97f, 1f), 0f),
                new GradientColorKey(new Color(0.6f, 0.88f, 1f), 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.95f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(splashFade);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        ParticleSystemRenderer psRenderer = ps.GetComponent<ParticleSystemRenderer>();
        if (psRenderer != null)
        {
            psRenderer.renderMode = ParticleSystemRenderMode.Stretch;
            psRenderer.lengthScale = 0.9f;
            psRenderer.velocityScale = 0.03f;
            psRenderer.sortingOrder = waterSortingOrder + splashSortingOrderOffset;
            psRenderer.material = GetOrCreateWaterMaterial();
        }
    }

    private void TriggerWaterSplash(Vector3 hitPoint, Vector3 hitNormal)
    {
        if (waterSplashParticles == null || splashParticlesPerHit <= 0)
            return;

        hitPoint.z = 0f;
        waterSplashParticles.transform.position = hitPoint;

        Vector3 splashDir = new Vector3(hitNormal.x, hitNormal.y, 0f);
        if (splashDir.sqrMagnitude < 0.0001f)
        {
            splashDir = Vector3.up;
        }
        else
        {
            splashDir.Normalize();
        }

        waterSplashParticles.transform.rotation = Quaternion.LookRotation(splashDir, Vector3.back);
        waterSplashParticles.Emit(splashParticlesPerHit);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayWaterSplash();
        }
    }

    private Material GetOrCreateWaterMaterial()
    {
        if (runtimeWaterMaterial != null)
            return runtimeWaterMaterial;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");

        runtimeWaterTexture = CreateWaterDropletTexture(32);

        if (shader != null)
        {
            runtimeWaterMaterial = new Material(shader);
            runtimeWaterMaterial.mainTexture = runtimeWaterTexture;
            if (runtimeWaterMaterial.HasProperty("_BaseMap"))
                runtimeWaterMaterial.SetTexture("_BaseMap", runtimeWaterTexture);
        }

        return runtimeWaterMaterial;
    }

    private static Texture2D CreateWaterDropletTexture(int size)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float half = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - dist);
                alpha *= alpha;
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return tex;
    }

    private void UpdateWaterSpray()
    {
        if (waterSprayParticles == null)
            return;

        bool isSpraying = autoSprayWater || Input.GetMouseButton(0) || Input.GetButton("Fire1");

        if (isSpraying)
        {
            if (!waterSprayParticles.isEmitting)
            {
                waterSprayParticles.Play();
            }

            if (AudioManager.Instance != null)
            {
                if (!wasSpraying)
                {
                    AudioManager.Instance.OnWaterSprayStarted();
                }
                else
                {
                    AudioManager.Instance.OnWaterSprayHeld();
                }
            }

            wasSpraying = true;
        }
        else
        {
            StopWaterSpray();
        }
    }

    private void StopWaterSpray()
    {
        wasSpraying = false;

        if (waterSprayParticles != null && waterSprayParticles.isEmitting)
        {
            waterSprayParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void OnDisable()
    {
        wasSpraying = false;

        if (waterSprayParticles != null)
            waterSprayParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (waterSplashParticles != null)
            waterSplashParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Restore OS cursor when script/game stopped
        Cursor.visible = true;
    }

    private void OnDestroy()
    {
        if (runtimeWaterMaterial != null)
            Destroy(runtimeWaterMaterial);

        if (runtimeWaterTexture != null)
            Destroy(runtimeWaterTexture);
    }
}

public class WaterParticleCollisionRelay : MonoBehaviour
{
    private ParticleSystem trackedParticleSystem;
    private readonly List<ParticleCollisionEvent> collisionEvents = new List<ParticleCollisionEvent>();
    private Action<Vector3, Vector3> onImpact;

    public void Initialize(ParticleSystem particleSystem, Action<Vector3, Vector3> impactCallback)
    {
        trackedParticleSystem = particleSystem;
        onImpact = impactCallback;
    }

    private void OnParticleCollision(GameObject other)
    {
        if (trackedParticleSystem == null || onImpact == null)
            return;

        int eventCount = ParticlePhysicsExtensions.GetCollisionEvents(trackedParticleSystem, other, collisionEvents);
        for (int i = 0; i < eventCount; i++)
        {
            ParticleCollisionEvent evt = collisionEvents[i];
            onImpact.Invoke(evt.intersection, evt.normal);
        }
    }
}
