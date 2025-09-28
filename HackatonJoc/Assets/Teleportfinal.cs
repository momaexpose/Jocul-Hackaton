// TreasureChest.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class TreasureChest : MonoBehaviour
{
    [Header("Settings")]
    public string endSceneName = "End";

    [Header("Fade Settings")]
    public float fadeDuration = 3f;
    public Image fadeImage; // Drag a white Image UI element here

    [Header("Effects (Optional)")]
    public AudioClip chestOpenSound;
    public ParticleSystem chestEffect;
    public GameObject chestModel;

    private AudioSource audioSource;
    private bool isActivated = false;

    void Start()
    {
        // Setup audio
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Setup fade image
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(false);
        }

        Debug.Log("Treasure chest ready - will fade to white and teleport to End.unity");
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Chest triggered by: {other.name}, Tag: {other.tag}");

        if (other.CompareTag("Player") && !isActivated)
        {
            isActivated = true;
            Debug.Log("Player touched treasure chest! Starting victory sequence...");

            // Start victory sequence with fade
            StartCoroutine(VictorySequence());
        }
    }

    System.Collections.IEnumerator VictorySequence()
    {
        // Play immediate effects
        PlayChestEffects();

        // Wait a moment for effects
        yield return new WaitForSeconds(0.5f);

        // Start fade to white
        Debug.Log("Starting fade to white...");
        yield return StartCoroutine(FadeToWhite());

        // Load end scene
        Debug.Log("Loading End scene...");
        SceneManager.LoadScene(endSceneName);
    }

    System.Collections.IEnumerator FadeToWhite()
    {
        if (fadeImage == null)
        {
            Debug.LogError("Fade image not assigned! Cannot fade to white.");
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

            // Smooth fade curve
            alpha = Mathf.SmoothStep(0f, 1f, alpha);

            fadeImage.color = Color.Lerp(startColor, endColor, alpha);
            yield return null;
        }

        // Ensure it's fully white
        fadeImage.color = endColor;
        Debug.Log("Fade to white complete");
    }

    void PlayChestEffects()
    {
        // Play sound
        if (chestOpenSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(chestOpenSound);
            Debug.Log("Playing chest open sound");
        }

        // Play particle effect
        if (chestEffect != null)
        {
            chestEffect.Play();
            Debug.Log("Playing chest particle effect");
        }

        // Optional: Animate chest opening
        if (chestModel != null)
        {
            Debug.Log("Chest opened!");
        }
    }
}