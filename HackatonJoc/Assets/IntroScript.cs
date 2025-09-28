using UnityEngine;
using UnityEngine.UI;      // for legacy UI Text
using TMPro;              // for TextMeshPro (optional)
using System.Collections;

public class IntroObjectivesNoCanvasGroup : MonoBehaviour
{
    [Header("References")]
    public Text legacyText;             // if using old UI Text
    public TextMeshProUGUI tmpText;     // if using TMP

    [Header("Timings")]
    public float fadeInDuration = 1f;
    public float fadeOutDuration = 1f;

    private bool showing = true;
    private bool canFadeOut = false;

    private void Start()
    {
        if (legacyText == null && tmpText == null)
        {
            Debug.LogError("[IntroObjectivesNoCanvasGroup] Assign either Legacy Text or TMP text.");
            return;
        }

        SetAlpha(0f); // start invisible

        StartCoroutine(FadeText(0f, 1f, fadeInDuration, () =>
        {
            canFadeOut = true;
        }));
    }

    private void Update()
    {
        if (canFadeOut && showing && Input.GetKeyDown(KeyCode.Return))
        {
            showing = false;
            StartCoroutine(FadeText(1f, 0f, fadeOutDuration, () =>
            {
                if (legacyText != null)
                    legacyText.gameObject.SetActive(false);
                if (tmpText != null)
                    tmpText.gameObject.SetActive(false);
            }));
        }
    }

    private IEnumerator FadeText(float from, float to, float duration, System.Action onComplete = null)
    {
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Lerp(from, to, t / duration);
            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(to);
        onComplete?.Invoke();
    }

    private void SetAlpha(float a)
    {
        if (legacyText != null)
        {
            Color c = legacyText.color;
            c.a = a;
            legacyText.color = c;
        }

        if (tmpText != null)
        {
            Color c = tmpText.color;
            c.a = a;
            tmpText.color = c;
        }
    }
}
