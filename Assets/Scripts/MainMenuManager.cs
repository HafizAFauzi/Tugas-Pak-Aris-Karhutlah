using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Scene Navigation")]
    [SerializeField]
    [Tooltip("Name of the gameplay scene to load when Play is clicked")]
    private string gameplaySceneName = "DuckHunt";

    [Header("UI Button References")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        EnsureDefaultButtonFonts();

        if (playButton != null && playButton.onClick.GetPersistentEventCount() == 0)
        {
            playButton.onClick.AddListener(PlayGame);
        }

        if (quitButton != null && quitButton.onClick.GetPersistentEventCount() == 0)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void QuitGame()
    {
        Debug.Log("[MainMenu] Quit Game requested.");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void EnsureDefaultButtonFonts()
    {
        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (defaultFont == null)
            defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        if (defaultFont == null)
            return;

        Text[] texts = FindObjectsOfType<Text>(true);
        for (int i = 0; i < texts.Length; i++)
        {
            if (texts[i] != null && texts[i].font == null)
                texts[i].font = defaultFont;
        }
    }
}
