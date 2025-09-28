// MainMenuManager.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenuManager : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage; // Drag a white Image UI element here
    public float animationDuration = 5f;
    public float fadeDuration = 2f;
    public string gameSceneName = "Game"; // Change to your first game scene

    [Header("Animation")]
    public Animator menuAnimator; // Optional: if you have menu animations

    private bool isStarting = false;

    void Start()
    {
        // Make sure fade image starts transparent
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(false);
        }

        // Make sure cursor is visible
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;
    }

    public void OnNewGameClicked()
    {
        if (isStarting) return; // Prevent multiple clicks

        isStarting = true;
        Debug.Log("New Game clicked - starting animation sequence");

        // Start the animation and fade sequence
        StartCoroutine(NewGameSequence());
    }

    IEnumerator NewGameSequence()
    {
        // Optional: Trigger menu animation
        if (menuAnimator != null)
        {
            menuAnimator.SetTrigger("StartGame"); // You'd need to create this trigger
        }

        // Wait for animation duration
        Debug.Log($"Playing animation for {animationDuration} seconds...");
        yield return new WaitForSeconds(animationDuration);

        // Start fade to white
        Debug.Log("Starting fade to white...");
        yield return StartCoroutine(FadeToWhite());

        // Load game scene
        Debug.Log($"Loading {gameSceneName} scene...");
        SceneManager.LoadScene(gameSceneName);
    }

    IEnumerator FadeToWhite()
    {
        if (fadeImage == null)
        {
            Debug.LogError("Fade image not assigned!");
            yield break;
        }

        // Activate fade image
        fadeImage.gameObject.SetActive(true);

        // Fade from transparent to white
        float elapsedTime = 0f;
        Color startColor = fadeImage.color;
        Color endColor = new Color(1f, 1f, 1f, 1f); // White, fully opaque

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = elapsedTime / fadeDuration;

            fadeImage.color = Color.Lerp(startColor, endColor, alpha);
            yield return null;
        }

        // Ensure it's fully white
        fadeImage.color = endColor;
        Debug.Log("Fade to white complete");
    }

    // Optional: Other menu buttons
    public void OnQuitClicked()
    {
        Debug.Log("Quit clicked");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnOptionsClicked()
    {
        Debug.Log("Options clicked");
        // Add options menu logic here
    }
}