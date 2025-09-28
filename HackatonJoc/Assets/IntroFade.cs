using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class IntroFade : MonoBehaviour
{
    [Header("References")]
    public RawImage introImage;       // RawImage instead of Image
    public float showDuration = 6f;   // How long to stay visible
    public float fadeDuration = 1.5f; // Fade-out speed
    public bool useUnscaledTime = true;

    private void Start()
    {
        if (introImage == null)
        {
            Debug.LogError("[IntroFade] No introImage assigned!");
            return;
        }

        // Ensure logo starts fully visible
        Color c = introImage.color;
        introImage.color = new Color(c.r, c.g, c.b, 1f);

        // Start fade sequence
        StartCoroutine(FadeSequence());
    }

    private IEnumerator FadeSequence()
    {
        // Wait while fully visible
        yield return new WaitForSecondsRealtime(showDuration);

        // Fade out
        float t = 0f;
        Color start = introImage.color;
        while (t < fadeDuration)
        {
            t += (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
            float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
            introImage.color = new Color(start.r, start.g, start.b, alpha);
            yield return null;
        }

        // Disable after fade
        introImage.gameObject.SetActive(false);
    }
}
