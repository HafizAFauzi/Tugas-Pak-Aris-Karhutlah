using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Timer Settings")]
    [SerializeField]
    [Tooltip("Initial countdown duration in seconds")]
    private float gameDuration = 30f;

    [Header("Score Settings")]
    [SerializeField]
    [Tooltip("Score awarded each time a target is eliminated")]
    private int scorePerTarget = 10;

    [Header("Restart & Persistence Settings")]
    [SerializeField]
    [Tooltip("If true, RestartGame reloads the active scene; if false, resets state manually without reloading")]
    private bool reloadSceneOnRestart = true;

    [SerializeField]
    [Tooltip("Optional persistence across scene loads; UI references are safely re-created/re-enabled after restart")]
    private bool dontDestroyOnLoad = false;

    [Header("UI References (Optional - Auto-created at Runtime if Null)")]
    [SerializeField] private Text timerText;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timeModifierFeedbackText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Text gameOverScoreText;

    private float remainingTime;
    private int currentScore;
    private bool isGameOver;
    private Coroutine feedbackCoroutine;
    private Canvas hudCanvas;

    public bool IsGameOver => isGameOver;
    public float RemainingTime => remainingTime;
    public int CurrentScore => currentScore;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void RegisterSceneLoadHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        AutoCreateGameManager();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (FindObjectOfType<MainMenuManager>() != null)
        {
            if (Instance != null)
            {
                Instance.SetGameplayUIActive(false);
                if (Instance.gameOverPanel != null)
                    Instance.gameOverPanel.SetActive(false);
                Destroy(Instance.gameObject);
                Instance = null;
            }
            return;
        }

        if (Instance != null)
        {
            Instance.ResetGameState();
            return;
        }

        AutoCreateGameManager();
    }

    private static void AutoCreateGameManager()
    {
        if (Instance != null || FindObjectOfType<GameManager>() != null)
            return;

        // Do not auto-create in menu scenes
        if (FindObjectOfType<MainMenuManager>() != null)
            return;

        // Only auto-create in gameplay scenes that have a Player or Target
        if (FindObjectOfType<Player>() == null && FindObjectOfType<Target>() == null)
            return;

        GameObject gmObj = new GameObject("GameManager");
        gmObj.AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (FindObjectOfType<MainMenuManager>() != null)
        {
            Destroy(gameObject);
            return;
        }

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;

        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }

        remainingTime = Mathf.Max(0f, gameDuration);
        currentScore = 0;
        isGameOver = false;
    }

    private void Start()
    {
        ResetGameState();
    }

    private void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                RestartGame();
            }
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            TriggerGameOver();
            return;
        }

        UpdateTimerUI();
    }

    public void OnTargetEliminated(float timeModifier)
    {
        if (isGameOver)
            return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayTargetExtinguished(timeModifier);
        }

        currentScore += scorePerTarget;
        UpdateScoreUI();

        remainingTime = Mathf.Max(0f, remainingTime + timeModifier);
        UpdateTimerUI();
        ShowTimeModifierFeedback(timeModifier);

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            TriggerGameOver();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        if (reloadSceneOnRestart)
        {
            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
        else
        {
            ResetGameState();
        }
    }

    public void ResetGameState()
    {
        Time.timeScale = 1f;
        remainingTime = Mathf.Max(0f, gameDuration);
        currentScore = 0;
        isGameOver = false;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetGameplayActive(true);
        }

        if (feedbackCoroutine != null)
        {
            StopCoroutine(feedbackCoroutine);
            feedbackCoroutine = null;
        }

        EnsureUIExists();
        SetGameplayUIActive(true);

        if (timeModifierFeedbackText != null)
            timeModifierFeedbackText.gameObject.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateTimerUI();
        UpdateScoreUI();

        if (!reloadSceneOnRestart)
        {
            Target[] targets = FindObjectsOfType<Target>(true);
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] != null)
                    targets[i].ResetTargetForNewGame();
            }

            if (FindObjectOfType<Player>() != null)
                Cursor.visible = false;
        }
    }

    private void SetGameplayUIActive(bool active)
    {
        if (hudCanvas != null)
        {
            if (!hudCanvas.gameObject.activeSelf)
                hudCanvas.gameObject.SetActive(true);
            hudCanvas.enabled = true;
        }

        if (timerText != null)
        {
            Canvas parentCanvas = timerText.GetComponentInParent<Canvas>(true);
            if (parentCanvas != null)
            {
                parentCanvas.gameObject.SetActive(true);
                parentCanvas.enabled = true;
            }
            timerText.gameObject.SetActive(active);
            timerText.enabled = active;
        }

        if (scoreText != null)
        {
            Canvas parentCanvas = scoreText.GetComponentInParent<Canvas>(true);
            if (parentCanvas != null)
            {
                parentCanvas.gameObject.SetActive(true);
                parentCanvas.enabled = true;
            }
            scoreText.gameObject.SetActive(active);
            scoreText.enabled = active;
        }
    }

    private void TriggerGameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;
        Cursor.visible = true;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetGameplayActive(false);
        }

        if (gameOverScoreText != null)
            gameOverScoreText.text = $"Final Score: {currentScore}";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    private void UpdateTimerUI()
    {
        if (timerText == null)
            return;

        timerText.text = $"TIME: {remainingTime:0.0}s";
        timerText.color = remainingTime <= 5f
            ? new Color(1f, 0.35f, 0.35f, 1f)
            : Color.white;
    }

    private void UpdateScoreUI()
    {
        if (scoreText == null)
            return;

        scoreText.text = $"SCORE: {currentScore}";
    }

    private void ShowTimeModifierFeedback(float timeModifier)
    {
        if (timeModifierFeedbackText == null)
            return;

        if (feedbackCoroutine != null)
            StopCoroutine(feedbackCoroutine);

        feedbackCoroutine = StartCoroutine(TimeModifierFeedbackRoutine(timeModifier));
    }

    private IEnumerator TimeModifierFeedbackRoutine(float timeModifier)
    {
        string sign = timeModifier >= 0f ? "+" : "";
        timeModifierFeedbackText.text = $"{sign}{timeModifier:0.0}s";
        timeModifierFeedbackText.color = timeModifier >= 0f
            ? new Color(0.4f, 1f, 0.45f, 1f)
            : new Color(1f, 0.4f, 0.4f, 1f);
        timeModifierFeedbackText.gameObject.SetActive(true);

        yield return new WaitForSeconds(1.2f);

        timeModifierFeedbackText.gameObject.SetActive(false);
        feedbackCoroutine = null;
    }

    private void EnsureUIExists()
    {
        EnsureEventSystemExists();

        // Clear destroyed references safely (e.g., if GameManager persisted across scene reload)
        if (hudCanvas == null)
            hudCanvas = null;

        if (timerText != null && scoreText != null && gameOverPanel != null)
        {
            if (hudCanvas == null)
                hudCanvas = timerText.GetComponentInParent<Canvas>(true);
            return;
        }

        Canvas canvas = hudCanvas != null ? hudCanvas : FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("GameHUDCanvas");
            canvasObj.transform.SetParent(transform, false);

            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1024f, 600f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        hudCanvas = canvas;

        Font font = GetDefaultFont();

        if (timerText == null)
        {
            timerText = CreateHUDText(
                canvas.transform,
                "TimerText",
                font,
                36,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -18f),
                new Vector2(300f, 56f),
                Color.white
            );
        }

        if (timeModifierFeedbackText == null)
        {
            timeModifierFeedbackText = CreateHUDText(
                canvas.transform,
                "TimeModifierFeedback",
                font,
                24,
                TextAnchor.MiddleCenter,
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0.5f, 1f),
                new Vector2(0f, -72f),
                new Vector2(200f, 36f),
                Color.green
            );
            timeModifierFeedbackText.gameObject.SetActive(false);
        }

        if (scoreText == null)
        {
            scoreText = CreateHUDText(
                canvas.transform,
                "ScoreText",
                font,
                30,
                TextAnchor.MiddleLeft,
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(0f, 1f),
                new Vector2(24f, -18f),
                new Vector2(280f, 50f),
                new Color(1f, 0.92f, 0.45f, 1f)
            );
        }

        if (gameOverPanel == null)
        {
            CreateGameOverUI(canvas.transform, font);
        }
    }

    private void CreateGameOverUI(Transform canvasTransform, Font font)
    {
        GameObject panelObj = new GameObject("GameOverPanel");
        panelObj.transform.SetParent(canvasTransform, false);

        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image overlay = panelObj.AddComponent<Image>();
        overlay.color = new Color(0f, 0f, 0f, 0.65f);

        CreateHUDText(
            panelObj.transform,
            "GameOverTitle",
            font,
            54,
            TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 65f),
            new Vector2(500f, 80f),
            new Color(1f, 0.35f, 0.35f, 1f)
        ).text = "TIME'S UP!";

        gameOverScoreText = CreateHUDText(
            panelObj.transform,
            "FinalScoreText",
            font,
            34,
            TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, 0f),
            new Vector2(420f, 60f),
            Color.white
        );

        // Restart button
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(panelObj.transform, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0.5f);
        btnRect.anchorMax = new Vector2(0.5f, 0.5f);
        btnRect.pivot = new Vector2(0.5f, 0.5f);
        btnRect.anchoredPosition = new Vector2(0f, -75f);
        btnRect.sizeDelta = new Vector2(220f, 54f);

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.2f, 0.65f, 0.95f, 1f);

        Button restartBtn = btnObj.AddComponent<Button>();
        restartBtn.onClick.AddListener(RestartGame);

        Text btnText = CreateHUDText(
            btnObj.transform,
            "RestartLabel",
            font,
            26,
            TextAnchor.MiddleCenter,
            Vector2.zero,
            Vector2.one,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            Vector2.zero,
            Color.white
        );
        btnText.text = "PLAY AGAIN (R)";

        gameOverPanel = panelObj;
        gameOverPanel.SetActive(false);
    }

    private static Text CreateHUDText(
        Transform parent,
        string name,
        Font font,
        int fontSize,
        TextAnchor alignment,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 pivot,
        Vector2 anchoredPos,
        Vector2 sizeDelta,
        Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Text text = textObj.AddComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = color;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(2f, -2f);

        return text;
    }

    private static void EnsureEventSystemExists()
    {
        if (FindObjectOfType<EventSystem>() != null)
            return;

        GameObject esObj = new GameObject("EventSystem");
        esObj.AddComponent<EventSystem>();
        esObj.AddComponent<StandaloneInputModule>();
    }

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font == null)
            font = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return font;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
