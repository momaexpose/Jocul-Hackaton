using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("References (assign in Inspector or name objects ButtonsPanel / FadeImage / Boat)")]
    public GameObject buttonsPanel;   // parent of NewGame + Quit buttons (UI)
    public Image fadeImage;           // full-screen UI Image (white), alpha 0 at start
    public GameObject boat;           // boat GameObject

    [Header("Timings")]
    public float buttonsDelay = 7f;       // seconds before buttons show
    public float transitionDelay = 5f;    // seconds before fade starts
    public float fadeDuration = 1.5f;     // fade to white duration
    public bool useUnscaledTime = true;   // use real-time even if game is paused

    [Header("Boat speed (start -> end)")]
    public float startSpeed = 0.5f;
    public float endSpeed = 15f;

    // internals
    private CanvasGroup buttonsCanvasGroup;
    private bool startBoat = false;
    private float elapsedBoatTime = 0f;

    private void Start()
    {
        Debug.Log("[MainMenu] Start - validating references.");

        // Setup buttons CanvasGroup
        if (buttonsPanel != null)
        {
            buttonsCanvasGroup = buttonsPanel.GetComponent<CanvasGroup>();
            if (buttonsCanvasGroup == null)
                buttonsCanvasGroup = buttonsPanel.AddComponent<CanvasGroup>();

            // hide at start
            buttonsCanvasGroup.alpha = 0f;
            buttonsCanvasGroup.interactable = false;
            buttonsCanvasGroup.blocksRaycasts = false;
            buttonsPanel.SetActive(true);
        }

        // Setup fade image (white screen overlay)
        if (fadeImage != null)
        {
            fadeImage.color = new Color(1f, 1f, 1f, 0f); // transparent white
        }

        // Show buttons after delay
        StartCoroutine(ShowButtonsAfterDelay());
    }

    private IEnumerator ShowButtonsAfterDelay()
    {
        yield return new WaitForSecondsRealtime(buttonsDelay);

        if (buttonsCanvasGroup != null)
            StartCoroutine(FadeCanvasGroup(buttonsCanvasGroup, 0f, 1f, 0.5f));
        else if (buttonsPanel != null)
            buttonsPanel.SetActive(true);
    }

    public void NewGame()
    {
        HideButtonsImmediate();
        startBoat = true;
        elapsedBoatTime = 0f;
        StartCoroutine(TransitionToIsland());
    }

    public void QuitGame()
    {
        HideButtonsImmediate();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void HideButtonsImmediate()
    {
        if (buttonsCanvasGroup != null)
            StartCoroutine(FadeCanvasGroup(buttonsCanvasGroup, buttonsCanvasGroup.alpha, 0f, 0.2f));
        else if (buttonsPanel != null)
            buttonsPanel.SetActive(false);
    }

    private IEnumerator TransitionToIsland()
    {
        yield return new WaitForSecondsRealtime(transitionDelay);

        if (fadeImage != null)
        {
            float t = 0f;
            while (t < fadeDuration)
            {
                t += (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
                float a = Mathf.Clamp01(t / fadeDuration);
                fadeImage.color = new Color(1f, 1f, 1f, a); // fade to white
                yield return null;
            }
        }

        SceneManager.LoadScene("Island");
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float from, float to, float duration)
    {
        float t = 0f;
        cg.alpha = from;
        cg.interactable = false;
        cg.blocksRaycasts = false;
        while (t < duration)
        {
            t += (useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
            cg.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
            yield return null;
        }
        cg.alpha = to;
        cg.interactable = to > 0.5f;
        cg.blocksRaycasts = to > 0.5f;
    }

    private void Update()
    {
        if (startBoat && boat != null)
        {
            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            elapsedBoatTime += dt;

            float progress = Mathf.Clamp01(elapsedBoatTime / transitionDelay);
            float eased = Mathf.Pow(progress, 3f); // ease out
            float currentSpeed = Mathf.Lerp(startSpeed, endSpeed, eased);

            boat.transform.Translate(Vector3.right * currentSpeed * dt);
        }
    }
}
