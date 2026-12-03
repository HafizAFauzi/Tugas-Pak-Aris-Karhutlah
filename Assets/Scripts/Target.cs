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
}
