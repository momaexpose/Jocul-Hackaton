using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Ending Settings")]
    public string ending1SceneName = "Ending1"; // Scene names for your endings
    public string ending2SceneName = "Ending2";
    public bool useSceneTransitions = true;

    [Header("Ending Events")]
    public UnityEngine.Events.UnityEvent onEnding1Selected;
    public UnityEngine.Events.UnityEvent onEnding2Selected;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void TriggerEnding1()
    {
        Debug.Log("Triggering Ending 1: Staying with the old man and keeping the treasure");

        // Invoke Unity Events if set up in inspector
        onEnding1Selected?.Invoke();

        if (useSceneTransitions)
        {
            // Load ending scene
            if (!string.IsNullOrEmpty(ending1SceneName))
            {
                SceneManager.LoadScene(ending1SceneName);
            }
        }
        else
        {
            // Handle ending in current scene
            HandleEnding1InCurrentScene();
        }
    }

    public void TriggerEnding2()
    {
        Debug.Log("Triggering Ending 2: Giving up treasure to see family again");

        // Invoke Unity Events if set up in inspector
        onEnding2Selected?.Invoke();

        if (useSceneTransitions)
        {
            // Load ending scene
            if (!string.IsNullOrEmpty(ending2SceneName))
            {
                SceneManager.LoadScene(ending2SceneName);
            }
        }
        else
        {
            // Handle ending in current scene
            HandleEnding2InCurrentScene();
        }
    }

    void HandleEnding1InCurrentScene()
    {
        // Add your ending 1 logic here
        // Examples:
        // - Show ending cutscene
        // - Change environment
        // - Display ending text
        // - Play ending music

        ShowEndingMessage("Ai ales să rămâi cu bătrânul pe insulă și să păstrezi comoara. Viața ta va fi bogată, dar solitară...");
    }

    void HandleEnding2InCurrentScene()
    {
        // Add your ending 2 logic here
        // Examples:
        // - Show different cutscene
        // - Transport player
        // - Display different ending text
        // - Play different music

        ShowEndingMessage("Ai ales să renunți la comoara pentru a-ți revedea familia. Dragostea este adevărata comoară...");
    }

    void ShowEndingMessage(string message)
    {
        // Simple ending message display
        // You can replace this with more sophisticated UI

        GameObject endingCanvas = new GameObject("EndingCanvas");
        Canvas canvas = endingCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // Add CanvasScaler
        var scaler = endingCanvas.AddComponent<UnityEngine.UI.CanvasScaler>();
        scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Add GraphicRaycaster
        endingCanvas.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        // Create text object
        GameObject textObj = new GameObject("EndingText");
        textObj.transform.SetParent(endingCanvas.transform);

        var text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
        text.text = message;
        text.fontSize = 24;
        text.alignment = TMPro.TextAlignmentOptions.Center;
        text.color = Color.white;

        // Set rect transform
        var rectTransform = textObj.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 0);
        rectTransform.anchorMax = new Vector2(1, 1);
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    // Optional: Methods to restart or quit
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Load first scene
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}