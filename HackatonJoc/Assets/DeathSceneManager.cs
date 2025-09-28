// DeathSceneManager.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DeathSceneManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI deathText;
    public TextMeshProUGUI instructionText;
    public Image backgroundImage; // Optional dark background

    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Text Settings")]
    public string deathMessage = "AI MURIT";
    public string instructionMessage = "Apasă ESC pentru Main Menu";

    [Header("Visual Effects")]
    public float fadeInDuration = 2f;
    public Color backgroundColor = Color.black;
    public Color textColor = Color.red;
    public Color instructionColor = Color.white;

    void Start()
    {
        Debug.Log("Death scene loaded");

        // Setup cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        // Setup UI
        SetupDeathUI();

        // Start fade in effect
        StartCoroutine(FadeInEffect());
    }

    void Update()
    {
        // Press ESC to return to main menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("ESC pressed - returning to main menu");
            ReturnToMainMenu();
        }

        // Optional: Also allow ENTER or SPACE
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Return/Space pressed - returning to main menu");
            ReturnToMainMenu();
        }
    }

    void SetupDeathUI()
    {
        // Setup background
        if (backgroundImage != null)
        {
            backgroundImage.color = backgroundColor;
        }

        // Setup death text
        if (deathText != null)
        {
            deathText.text = deathMessage;
            deathText.color = textColor;
            deathText.fontSize = 60f; // Large dramatic text
        }

        // Setup instruction text
        if (instructionText != null)
        {
            instructionText.text = instructionMessage;
            instructionText.color = instructionColor;
            instructionText.fontSize = 24f;
        }
    }

    System.Collections.IEnumerator FadeInEffect()
    {
        float elapsedTime = 0f;

        // Start with transparent text
        if (deathText != null)
        {
            Color startColor = textColor;
            startColor.a = 0f;
            deathText.color = startColor;
        }

        if (instructionText != null)
        {
            Color startColor = instructionColor;
            startColor.a = 0f;
            instructionText.color = startColor;
        }

        // Fade in death text first
        while (elapsedTime < fadeInDuration * 0.6f)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / (fadeInDuration * 0.6f);

            if (deathText != null)
            {
                Color newColor = textColor;
                newColor.a = alpha;
                deathText.color = newColor;
            }

            yield return null;
        }

        // Ensure death text is fully visible
        if (deathText != null)
        {
            deathText.color = textColor;
        }

        // Wait a moment
        yield return new WaitForSeconds(0.5f);

        // Fade in instruction text
        elapsedTime = 0f;
        while (elapsedTime < fadeInDuration * 0.4f)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / (fadeInDuration * 0.4f);

            if (instructionText != null)
            {
                Color newColor = instructionColor;
                newColor.a = alpha;
                instructionText.color = newColor;
            }

            yield return null;
        }

        // Ensure instruction text is fully visible
        if (instructionText != null)
        {
            instructionText.color = instructionColor;
        }

        Debug.Log("Death scene fade in complete");
    }

    void ReturnToMainMenu()
    {
        Debug.Log("Loading main menu...");

        // Optional: Clear any session data for fresh start
        ClearGameData();

        // Load main menu
        try
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load main menu: {e.Message}");

            // Try alternative names
            try
            {
                SceneManager.LoadScene("mainmenu");
            }
            catch
            {
                try
                {
                    SceneManager.LoadScene("Menu");
                }
                catch
                {
                    Debug.LogError("Could not load any main menu scene!");
                }
            }
        }
    }

    void ClearGameData()
    {
        // Clear any session data so player starts fresh
        Debug.Log("Clearing game data for fresh start");

        // You can add any cleanup here if needed
        // For example: PlayerPrefs.DeleteAll() if you want to reset everything
    }

    // Optional: Method that can be called by UI button
    public void OnMainMenuButton()
    {
        ReturnToMainMenu();
    }
}