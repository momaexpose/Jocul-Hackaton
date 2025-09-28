using UnityEngine;

public class JumpBoost : MonoBehaviour
{
    private float currentJumpMultiplier = 1f;
    private float boostEndTime = 0f;
    private bool isBoostActive = false;
    private float originalJumpHeight;

    private BeanController beanController;

    void Start()
    {
        // Find the BeanController on this GameObject
        beanController = GetComponent<BeanController>();

        if (beanController == null)
        {
            Debug.LogWarning("JumpBoost: No BeanController found! Jump boost won't work.");
        }
        else
        {
            // Store original jump height
            originalJumpHeight = beanController.jumpHeight;
            Debug.Log($"JumpBoost: Found BeanController. Original jump height: {originalJumpHeight}");
        }
    }

    void Update()
    {
        // Check if boost should end
        if (isBoostActive && Time.time >= boostEndTime)
        {
            EndBoost();
        }
    }

    public void ApplyBoost(float multiplier, float duration)
    {
        if (beanController == null)
        {
            Debug.LogError("Cannot apply jump boost - no BeanController found!");
            return;
        }

        // Store original if not already boosted
        if (!isBoostActive)
        {
            originalJumpHeight = beanController.jumpHeight;
        }

        // Apply boost
        currentJumpMultiplier = multiplier;
        beanController.jumpHeight = originalJumpHeight * multiplier;
        boostEndTime = Time.time + duration;
        isBoostActive = true;

        Debug.Log($"Jump boost applied! Original: {originalJumpHeight}, New: {beanController.jumpHeight}, Duration: {duration}s");

        // Optional: Add visual effect
        StartCoroutine(BoostEffect());
    }

    void EndBoost()
    {
        if (beanController != null)
        {
            // Restore original jump height
            beanController.jumpHeight = originalJumpHeight;
            Debug.Log($"Jump boost ended! Restored jump height to: {originalJumpHeight}");
        }

        currentJumpMultiplier = 1f;
        isBoostActive = false;
    }

    System.Collections.IEnumerator BoostEffect()
    {
        // Optional: Add particle effects, screen effects, etc.
        // For now, just change player color temporarily
        Renderer playerRenderer = GetComponent<Renderer>();
        Color originalColor = Color.white;

        if (playerRenderer != null)
        {
            originalColor = playerRenderer.material.color;
            playerRenderer.material.color = Color.cyan; // Boost color
            Debug.Log("Player color changed to cyan (boost active)");
        }

        // Wait for boost to end
        while (isBoostActive)
        {
            yield return null;
        }

        // Restore original color
        if (playerRenderer != null)
        {
            playerRenderer.material.color = originalColor;
            Debug.Log("Player color restored (boost ended)");
        }
    }

    // Public getters for UI or other scripts
    public bool IsBoostActive()
    {
        return isBoostActive;
    }

    public float GetTimeRemaining()
    {
        if (isBoostActive)
            return Mathf.Max(0f, boostEndTime - Time.time);
        return 0f;
    }

    public float GetCurrentMultiplier()
    {
        return currentJumpMultiplier;
    }

    // Debug info
    void OnGUI()
    {
        if (isBoostActive)
        {
            GUI.Label(new Rect(10, 10, 300, 20), $"Jump Boost: {GetTimeRemaining():F1}s remaining");
            GUI.Label(new Rect(10, 30, 300, 20), $"Jump Multiplier: {currentJumpMultiplier:F2}x");
            if (beanController != null)
                GUI.Label(new Rect(10, 50, 300, 20), $"Current Jump Height: {beanController.jumpHeight:F1}");
        }
    }
}