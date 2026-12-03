using UnityEngine;

/// <summary>
/// Applies smooth mouse-driven 2D parallax movement to a MainMenu hierarchy layer
/// relative to its initial local position.
/// </summary>
public class MainMenuParallax : MonoBehaviour
{
    [Header("Parallax Settings")]
    [SerializeField]
    [Tooltip("Maximum local position offset (X, Y) in world units at screen edges.")]
    private Vector2 parallaxAmount = new Vector2(0.25f, 0.1f);

    [SerializeField]
    [Tooltip("Smoothing speed for interpolating toward the target parallax offset.")]
    private float smoothSpeed = 6f;

    [SerializeField]
    [Tooltip("Invert movement relative to cursor direction for natural depth feel.")]
    private bool invertDirection = true;

    [Header("Sensor Input Settings")]
    [SerializeField]
    [Tooltip("Gunakan input sensor ADXL345 (X & Y) untuk parallax jika terhubung.")]
    private bool useSensorInput = true;

    [SerializeField]
    private ADXL345SerialInput sensorInput;

    private Vector3 initialLocalPosition;

    private void Awake()
    {
        initialLocalPosition = transform.localPosition;
        if (sensorInput == null)
            sensorInput = FindObjectOfType<ADXL345SerialInput>();
    }

    private void OnDisable()
    {
        transform.localPosition = initialLocalPosition;
    }

    private void Update()
    {
        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        float normalizedX;
        float normalizedY;

        if (useSensorInput && sensorInput != null && sensorInput.IsConnected)
        {
            normalizedX = sensorInput.NormalizedX;
            normalizedY = 0f;
        }
        else
        {
            Vector3 mousePos = Input.mousePosition;
            normalizedX = Mathf.Clamp((mousePos.x / Screen.width) * 2f - 1f, -1f, 1f);
            normalizedY = Mathf.Clamp((mousePos.y / Screen.height) * 2f - 1f, -1f, 1f);
        }

        float directionSign = invertDirection ? -1f : 1f;
        Vector3 targetOffset = new Vector3(
            normalizedX * parallaxAmount.x * directionSign,
            normalizedY * parallaxAmount.y * directionSign,
            0f
        );

        Vector3 targetPosition = initialLocalPosition + targetOffset;
        float t = 1f - Mathf.Exp(-Mathf.Max(0.01f, smoothSpeed) * Time.unscaledDeltaTime);
        transform.localPosition = Vector3.Lerp(transform.localPosition, targetPosition, t);
    }
}
