using System.Collections;
using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 3.5f;
    public int direction = 1;

    [Header("Animation & Visuals")]
    public Transform visualRoot; // Target sprite to scale/flip (e.g. duck sprite)
    [Tooltip("Opsional: Transform objek api (Fire) yang mengecil saat disemprot air agar pohon/stick tetap diam")]
    public Transform fireVisual;
    public Collider2D targetCollider;

    [Header("Respawn Settings")]
    [SerializeField]
    [Tooltip("Delay in seconds before the target respawns after being eliminated")]
    private float respawnDelay = 3.0f;

    [Header("Water Spray Settings")]
    [SerializeField]
    [Tooltip("Continuous water spray duration (in seconds) required to eliminate this target")]
    private float requiredSprayDuration = 0.75f;

    [SerializeField]
    [Tooltip("Grace period (in seconds) between consecutive particle hits so discrete droplets count as continuous")]
    private float sprayGracePeriod = 0.15f;

    [SerializeField]
    [Tooltip("Minimum visual scale multiplier just before the target is eliminated")]
    private float minScaleAtDeath = 0.15f;

    [Header("Time Modifier Settings")]
    [SerializeField]
    [Tooltip("Minimum random time modifier (seconds) applied when this target is eliminated")]
    private float minTimeModifier = -1f;

    [SerializeField]
    [Tooltip("Maximum random time modifier (seconds) applied when this target is eliminated")]
    private float maxTimeModifier = 5f;

    [SerializeField]
    [Tooltip("Interval (in seconds) to re-roll the time modifier while target is active")]
    private float modifierRerollInterval = 3f;

    [SerializeField]
    [Tooltip("Current active time modifier value for this target")]
    private float currentTimeModifier;

    [Header("Time Modifier Visual Indicator")]
    [SerializeField]
    [Tooltip("Neutral color when time modifier is near 0")]
    private Color neutralColor = Color.white;

    [SerializeField]
    [Tooltip("Deep red color when time modifier reaches minimum (-1)")]
    private Color negativeColor = Color.red;

    [SerializeField]
    [Tooltip("Bright green color when time modifier reaches maximum (+5)")]
    private Color positiveColor = Color.green;

    [SerializeField]
    [Tooltip("Smooth color transition speed when modifier re-rolls (0 = instant)")]
    private float colorTransitionSpeed = 8f;

    [Header("Extinguish Smoke & Shake Settings")]
    [Tooltip("Optional smoke ParticleSystem; if null, one is created at runtime")]
    public ParticleSystem extinguishSmokeParticles;

    [Tooltip("Number of smoke puffs emitted when fire is extinguished")]
    public int smokeBurstCount = 24;

    [Tooltip("Sorting order for the extinguish smoke particles")]
    public int smokeSortingOrder = 55;

    [Tooltip("Screen shake duration (seconds) when fire is extinguished")]
    public float shakeDuration = 0.16f;

    [Tooltip("Screen shake intensity (world units) when fire is extinguished")]
    public float shakeMagnitude = 0.12f;

    private Camera mainCamera;
    private bool isEliminated = false;
    private bool isRegisteredBurning = false;
    private float horizontalExtent;
    private float initialScaleX = 1f;
    private float initialPositionY = 0f;
    private float bottomOffsetAtFullScale = 0f;
    private Vector3 initialTargetScale = Vector3.one;
    private Vector3 initialVisualScale = Vector3.one;
    private Vector3 initialFireScale = Vector3.one;
    private float currentSprayTime = 0f;
    private float lastSprayHitTime = -999f;
    private float modifierRerollTimer = 0f;
    private Renderer[] targetRenderers;
    private SpriteRenderer[] targetSpriteRenderers;
    private Color currentAppliedColor = Color.white;
    private Color targetModifierColor = Color.white;
    private Material runtimeSmokeMaterial;
    private Texture2D runtimeSmokeTexture;

    public float CurrentTimeModifier => currentTimeModifier;

    private void Awake()
    {
        if (visualRoot == null)
            visualRoot = transform;

        if (targetCollider == null)
            targetCollider = GetComponent<Collider2D>();

        targetRenderers = GetComponentsInChildren<Renderer>(true);
        targetSpriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        initialTargetScale = transform.localScale;
        if (fireVisual == null)
        {
            foreach (Transform child in GetComponentsInChildren<Transform>(true))
            {
                if (child != transform && child.name.IndexOf("fire", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    fireVisual = child;
                    break;
                }
            }
        }
        if (fireVisual != null)
        {
            initialFireScale = fireVisual.localScale;
        }
        initialScaleX = Mathf.Abs(visualRoot.localScale.x);
        initialVisualScale = new Vector3(
            initialScaleX,
            visualRoot.localScale.y,
            visualRoot.localScale.z
        );
    }

    private void OnEnable()
    {
        if (!isEliminated)
        {
            SetBurningAudioRegistered(true);
        }
    }

    private void OnDisable()
    {
        SetBurningAudioRegistered(false);
    }

    private void Start()
    {
        mainCamera = Camera.main;
        initialPositionY = transform.position.y;
        bottomOffsetAtFullScale = CalculateBottomOffset();
        RerollTimeModifier(true);
        UpdateScreenBounds();
        SetupExtinguishSmokeSystem();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        UpdateScreenBounds();
        UpdateTimeModifierCycle();
        UpdateTargetColorTransition();
        UpdateWaterSprayState();

        // 1. Horizontal movement
        transform.position += Vector3.right * (speed * direction * Time.deltaTime);

        // 2. Screen boundary bounce
        float currentX = transform.position.x;
        float camX = mainCamera != null ? mainCamera.transform.position.x : 0f;
        float rightBound = camX + horizontalExtent + 1.2f;
        float leftBound = camX - horizontalExtent - 1.2f;

        if (currentX > rightBound)
        {
            direction = -1;
        }
        else if (currentX < leftBound)
        {
            direction = 1;
        }

        // 3. Shrink target transform with bottom pivot (compensate Y position) and keep movement flip
        if (!isEliminated)
        {
            float sprayProgress = requiredSprayDuration > 0f
                ? Mathf.Clamp01(currentSprayTime / requiredSprayDuration)
                : 0f;
            float scaleMultiplier = Mathf.Lerp(1f, minScaleAtDeath, sprayProgress);

            if (fireVisual != null)
            {
                fireVisual.localScale = initialFireScale * scaleMultiplier;
            }
            else if (visualRoot != null && visualRoot != transform)
            {
                transform.localScale = initialTargetScale * scaleMultiplier;
                visualRoot.localScale = new Vector3(
                    initialVisualScale.x * direction,
                    initialVisualScale.y,
                    initialVisualScale.z
                );
            }
            else
            {
                transform.localScale = new Vector3(
                    Mathf.Abs(initialTargetScale.x) * scaleMultiplier * direction,
                    initialTargetScale.y * scaleMultiplier,
                    initialTargetScale.z * scaleMultiplier
                );
            }

            // Pertahankan posisi Y agar fire tetap di tempatnya (tidak turun ke bawah grass)
            Vector3 pos = transform.position;
            pos.y = initialPositionY;
            transform.position = pos;
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        if (isEliminated)
            return;

        if (other == null || other.GetComponent<ParticleSystem>() == null)
            return;

        lastSprayHitTime = Time.time;
    }

    private void UpdateWaterSprayState()
    {
        if (isEliminated)
            return;

        bool isBeingSprayed = (Time.time - lastSprayHitTime) <= sprayGracePeriod;

        if (isBeingSprayed)
        {
            currentSprayTime += Time.deltaTime;

            if (requiredSprayDuration <= 0f || currentSprayTime >= requiredSprayDuration)
            {
                StartCoroutine(RespawnRoutine());
            }
        }
        else if (currentSprayTime > 0f)
        {
            // Reset spray progress if not sprayed continuously
            currentSprayTime = 0f;
        }
    }

    private IEnumerator RespawnRoutine()
    {
        if (isEliminated)
            yield break;

        isEliminated = true;
        SetBurningAudioRegistered(false);
        currentSprayTime = 0f;
        lastSprayHitTime = -999f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnTargetEliminated(currentTimeModifier);
        }

        TriggerExtinguishEffects();

        // Disable collider and hide target visuals, while resetting scale back to initial size
        if (targetCollider != null)
            targetCollider.enabled = false;

        ResetVisualScale();
        SetTargetVisualsActive(false);

        yield return new WaitForSeconds(Mathf.Max(0f, respawnDelay));

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            yield break;

        // Respawn target with full initial scale and fresh time modifier + color
        RerollTimeModifier(true);
        ResetVisualScale();
        SetTargetVisualsActive(true);

        if (targetCollider != null)
            targetCollider.enabled = true;

        isEliminated = false;
        SetBurningAudioRegistered(true);
    }

    private void UpdateTimeModifierCycle()
    {
        if (isEliminated || modifierRerollInterval <= 0f)
            return;

        modifierRerollTimer += Time.deltaTime;
        if (modifierRerollTimer >= modifierRerollInterval)
        {
            modifierRerollTimer = 0f;
            RerollTimeModifier(false);
        }
    }

    private void RerollTimeModifier(bool immediateColor = false)
    {
        modifierRerollTimer = 0f;
        currentTimeModifier = Random.Range(minTimeModifier, maxTimeModifier);
        targetModifierColor = EvaluateModifierColor(currentTimeModifier);

        if (immediateColor || colorTransitionSpeed <= 0f)
        {
            ApplyTargetColor(targetModifierColor);
        }
    }

    private Color EvaluateModifierColor(float modifier)
    {
        if (modifier < 0f)
        {
            float t = minTimeModifier < 0f
                ? Mathf.Clamp01(modifier / minTimeModifier)
                : 1f;
            return Color.Lerp(neutralColor, negativeColor, t);
        }

        if (modifier > 0f)
        {
            float t = maxTimeModifier > 0f
                ? Mathf.Clamp01(modifier / maxTimeModifier)
                : 1f;
            return Color.Lerp(neutralColor, positiveColor, t);
        }

        return neutralColor;
    }

    private void UpdateTargetColorTransition()
    {
        if (isEliminated || colorTransitionSpeed <= 0f)
            return;

        if (currentAppliedColor == targetModifierColor)
            return;

        Color nextColor = Color.Lerp(currentAppliedColor, targetModifierColor, Time.deltaTime * colorTransitionSpeed);
        ApplyTargetColor(nextColor);
    }

    private void ApplyTargetColor(Color color)
    {
        currentAppliedColor = color;

        if (targetSpriteRenderers != null && targetSpriteRenderers.Length > 0)
        {
            for (int i = 0; i < targetSpriteRenderers.Length; i++)
            {
                if (targetSpriteRenderers[i] != null)
                    targetSpriteRenderers[i].color = color;
            }
            return;
        }

        if (targetRenderers != null)
        {
            for (int i = 0; i < targetRenderers.Length; i++)
            {
                if (targetRenderers[i] != null && targetRenderers[i].material != null)
                    targetRenderers[i].material.color = color;
            }
        }
    }

    private void ResetVisualScale()
    {
        if (visualRoot != null && visualRoot != transform)
        {
            transform.localScale = initialTargetScale;
            visualRoot.localScale = new Vector3(
                initialVisualScale.x * direction,
                initialVisualScale.y,
                initialVisualScale.z
            );
        }
        else
        {
            transform.localScale = new Vector3(
                Mathf.Abs(initialTargetScale.x) * direction,
                initialTargetScale.y,
                initialTargetScale.z
            );
        }

        Vector3 pos = transform.position;
        pos.y = initialPositionY;
        transform.position = pos;
    }

    private float CalculateBottomOffset()
    {
        bool hasBounds = false;
        float minY = transform.position.y;

        if (targetRenderers != null)
        {
            for (int i = 0; i < targetRenderers.Length; i++)
            {
                Renderer rend = targetRenderers[i];
                if (rend != null && rend.enabled && rend.gameObject.activeInHierarchy)
                {
                    float rendMinY = rend.bounds.min.y;
                    if (!hasBounds || rendMinY < minY)
                    {
                        minY = rendMinY;
                        hasBounds = true;
                    }
                }
            }
        }

        if (!hasBounds && targetCollider != null && targetCollider.enabled)
        {
            minY = targetCollider.bounds.min.y;
            hasBounds = true;
        }

        return hasBounds ? Mathf.Max(0f, transform.position.y - minY) : 0f;
    }

    private void SetTargetVisualsActive(bool active)
    {
        if (visualRoot != null && visualRoot != transform)
        {
            visualRoot.gameObject.SetActive(active);
        }

        if (targetRenderers != null)
        {
            for (int i = 0; i < targetRenderers.Length; i++)
            {
                if (targetRenderers[i] != null)
                    targetRenderers[i].enabled = active;
            }
        }
    }

    private void UpdateScreenBounds()
    {
        if (mainCamera != null && mainCamera.orthographic)
        {
            horizontalExtent = mainCamera.orthographicSize * Screen.width / Screen.height;
        }
        else
        {
            horizontalExtent = 9f;
        }
    }

    // Click-based hit/flip disabled: target can only be eliminated via water spray particles.
    public void Shot(Vector3 hitPosition)
    {
    }

    public void ResetTargetForNewGame()
    {
        StopAllCoroutines();
        isEliminated = false;
        if (isActiveAndEnabled)
        {
            SetBurningAudioRegistered(true);
        }
        currentSprayTime = 0f;
        lastSprayHitTime = -999f;
        RerollTimeModifier(true);
        ResetVisualScale();
        SetTargetVisualsActive(true);

        if (targetCollider != null)
            targetCollider.enabled = true;
    }

    private void SetBurningAudioRegistered(bool registered)
    {
        if (isRegisteredBurning == registered)
            return;

        isRegisteredBurning = registered;
        if (registered)
        {
            AudioManager.RegisterBurningTarget();
        }
        else
        {
            AudioManager.UnregisterBurningTarget();
        }
    }

    private void SetupExtinguishSmokeSystem()
    {
        if (extinguishSmokeParticles != null)
            return;

        GameObject smokeObj = new GameObject("ExtinguishSmokeParticles");
        smokeObj.transform.SetParent(transform, false);
        extinguishSmokeParticles = smokeObj.AddComponent<ParticleSystem>();

        extinguishSmokeParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = extinguishSmokeParticles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.85f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.2f, 3.6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.45f, 0.95f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.gravityModifier = -0.35f;
        main.maxParticles = 120;
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(0.88f, 0.88f, 0.88f, 0.8f),
            new Color(0.52f, 0.52f, 0.52f, 0.6f)
        );

        var emission = extinguishSmokeParticles.emission;
        emission.enabled = false;

        var shape = extinguishSmokeParticles.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.3f;

        var limitVel = extinguishSmokeParticles.limitVelocityOverLifetime;
        limitVel.enabled = true;
        limitVel.dampen = 0.25f;
        limitVel.limit = 1.5f;
        limitVel.drag = 2.5f;

        var colorOverLifetime = extinguishSmokeParticles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient smokeFade = new Gradient();
        smokeFade.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(new Color(0.9f, 0.9f, 0.9f), 0f),
                new GradientColorKey(new Color(0.6f, 0.6f, 0.6f), 1f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(0.85f, 0f),
                new GradientAlphaKey(0.55f, 0.45f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(smokeFade);

        var sizeOverLifetime = extinguishSmokeParticles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.6f, 1f, 1.6f));

        ParticleSystemRenderer psRenderer = extinguishSmokeParticles.GetComponent<ParticleSystemRenderer>();
        if (psRenderer != null)
        {
            psRenderer.renderMode = ParticleSystemRenderMode.Billboard;
            psRenderer.sortingOrder = smokeSortingOrder;
            psRenderer.material = GetOrCreateSmokeMaterial();
        }
    }

    private void TriggerExtinguishEffects()
    {
        if (extinguishSmokeParticles != null && smokeBurstCount > 0)
        {
            Vector3 burstPos = fireVisual != null ? fireVisual.position : transform.position;
            burstPos.z = 0f;
            extinguishSmokeParticles.transform.position = burstPos;
            extinguishSmokeParticles.Emit(smokeBurstCount);
        }

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null && shakeDuration > 0f && shakeMagnitude > 0f)
        {
            CameraShakeEffect.Shake(mainCamera, shakeDuration, shakeMagnitude);
        }
    }

    private Material GetOrCreateSmokeMaterial()
    {
        if (runtimeSmokeMaterial != null)
            return runtimeSmokeMaterial;

        Shader shader = Shader.Find("Sprites/Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");

        runtimeSmokeTexture = CreateSmokeTexture(32);

        if (shader != null)
        {
            runtimeSmokeMaterial = new Material(shader);
            runtimeSmokeMaterial.mainTexture = runtimeSmokeTexture;
            if (runtimeSmokeMaterial.HasProperty("_BaseMap"))
                runtimeSmokeMaterial.SetTexture("_BaseMap", runtimeSmokeTexture);
        }

        return runtimeSmokeMaterial;
    }

    private static Texture2D CreateSmokeTexture(int size)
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
                alpha = alpha * alpha * (3f - 2f * alpha);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return tex;
    }

    private void OnDestroy()
    {
        if (runtimeSmokeMaterial != null)
            Destroy(runtimeSmokeMaterial);

        if (runtimeSmokeTexture != null)
            Destroy(runtimeSmokeTexture);
    }
}

public class CameraShakeEffect : MonoBehaviour
{
    private float shakeTimer;
    private float totalDuration;
    private float currentMagnitude;
    private Vector3 lastOffset;

    public static void Shake(Camera cam, float duration, float magnitude)
    {
        if (cam == null || duration <= 0f || magnitude <= 0f)
            return;

        CameraShakeEffect effect = cam.GetComponent<CameraShakeEffect>();
        if (effect == null)
            effect = cam.gameObject.AddComponent<CameraShakeEffect>();

        effect.Trigger(duration, magnitude);
    }

    public void Trigger(float duration, float magnitude)
    {
        totalDuration = Mathf.Max(totalDuration, duration);
        shakeTimer = Mathf.Max(shakeTimer, duration);
        currentMagnitude = Mathf.Max(currentMagnitude, magnitude);
    }

    private void LateUpdate()
    {
        if (lastOffset != Vector3.zero)
        {
            transform.position -= lastOffset;
            lastOffset = Vector3.zero;
        }

        if (shakeTimer <= 0f)
        {
            totalDuration = 0f;
            currentMagnitude = 0f;
            return;
        }

        shakeTimer -= Time.unscaledDeltaTime;
        if (shakeTimer <= 0f)
        {
            shakeTimer = 0f;
            totalDuration = 0f;
            currentMagnitude = 0f;
            return;
        }

        float damper = totalDuration > 0f ? Mathf.Clamp01(shakeTimer / totalDuration) : 0f;
        Vector2 rnd = Random.insideUnitCircle * (currentMagnitude * damper);
        lastOffset = new Vector3(rnd.x, rnd.y, 0f);
        transform.position += lastOffset;
    }

    private void OnDisable()
    {
        if (lastOffset != Vector3.zero)
        {
            transform.position -= lastOffset;
            lastOffset = Vector3.zero;
        }
        shakeTimer = 0f;
        totalDuration = 0f;
        currentMagnitude = 0f;
    }
}
