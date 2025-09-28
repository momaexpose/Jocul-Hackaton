// UIBar.cs - Generic bar script for all types of bars
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIBar : MonoBehaviour
{
    [Header("Bar Components")]
    public Slider slider;
    public Image fillImage;
    public TextMeshProUGUI valueText;

    [Header("Bar Settings")]
    public string barName = "Bar";
    public bool showText = true;
    public bool showPercentage = false;

    [Header("Color Settings")]
    public Gradient colorGradient;
    public bool useColorGradient = true;

    private float maxValue = 100f;
    private float currentValue = 100f;

    private void Start()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        if (fillImage == null && slider != null)
            fillImage = slider.fillRect.GetComponent<Image>();

        UpdateVisuals();
    }

    public void SetMaxValue(float max)
    {
        maxValue = max;
        if (slider != null)
        {
            slider.maxValue = maxValue;
        }
        UpdateVisuals();
    }

    public void SetValue(float value)
    {
        currentValue = Mathf.Clamp(value, 0f, maxValue);

        if (slider != null)
        {
            slider.value = currentValue;
        }

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        // Update color based on current value percentage
        if (useColorGradient && fillImage != null && maxValue > 0)
        {
            float normalizedValue = currentValue / maxValue;
            fillImage.color = colorGradient.Evaluate(normalizedValue);
        }

        // Update text
        if (showText && valueText != null)
        {
            if (showPercentage)
            {
                float percentage = maxValue > 0 ? (currentValue / maxValue) * 100f : 0f;
                valueText.text = $"{barName}: {percentage:F0}%";
            }
            else
            {
                valueText.text = $"{barName}: {currentValue:F0}/{maxValue:F0}";
            }
        }
    }

    // Animation methods (optional)
    public void AnimateToValue(float targetValue, float duration = 0.5f)
    {
        StartCoroutine(AnimateValueCoroutine(targetValue, duration));
    }

    private System.Collections.IEnumerator AnimateValueCoroutine(float targetValue, float duration)
    {
        float startValue = currentValue;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float animatedValue = Mathf.Lerp(startValue, targetValue, t);
            SetValue(animatedValue);
            yield return null;
        }

        SetValue(targetValue);
    }
}