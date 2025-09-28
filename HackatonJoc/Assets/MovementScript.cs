using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class BeanController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    [Header("Camera Settings")]
    public float mouseSensitivity = 100f;
    public float maxLookX = 80f;
    public float minLookX = -80f;
    public Transform cameraHolder;      // drag in your CameraHolder

    [Header("Jump Boost (Auto-managed)")]
    public bool jumpBoostActive = false;
    public float jumpBoostMultiplier = 1f;
    public float jumpBoostEndTime = 0f;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float currentSpeed;
    private float xRotation = 0f;
    private float originalJumpHeight;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Store original jump height
        originalJumpHeight = jumpHeight;
    }

    private void Update()
    {
        HandleMovement();
        HandleMouseLook();
        HandleJumpBoost();

        // Debug test - Press J to manually test jump boost
        if (Input.GetKeyDown(KeyCode.J))
        {
            ApplyJumpBoost(2f, 10f); // 2x jump for 10 seconds
            Debug.Log("Manual jump boost applied!");
        }
    }

    private void HandleMovement()
    {
        // Ground check
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f; // keep grounded

        // WASD input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        // Sprint speed
        if (Input.GetKey(KeyCode.LeftShift))
            currentSpeed = sprintSpeed;
        else
            currentSpeed = walkSpeed;

        controller.Move(move * currentSpeed * Time.deltaTime);

        // Jump (uses current jumpHeight which might be boosted)
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            Debug.Log($"Jumped with height: {jumpHeight}");
        }

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minLookX, maxLookX);

        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    private void HandleJumpBoost()
    {
        // Check if jump boost should end
        if (jumpBoostActive && Time.time >= jumpBoostEndTime)
        {
            EndJumpBoost();
        }
    }

    // PUBLIC METHOD - Called by PirateTrader
    public void ApplyJumpBoost(float multiplier, float duration)
    {
        Debug.Log($"=== APPLYING JUMP BOOST ===");
        Debug.Log($"Original jump height: {originalJumpHeight}");

        jumpBoostMultiplier = multiplier;
        jumpHeight = originalJumpHeight * multiplier;
        jumpBoostEndTime = Time.time + duration;
        jumpBoostActive = true;

        Debug.Log($"NEW jump height: {jumpHeight}");
        Debug.Log($"Boost duration: {duration} seconds");
        Debug.Log($"Boost will end at: {jumpBoostEndTime}");
    }

    private void EndJumpBoost()
    {
        Debug.Log("=== ENDING JUMP BOOST ===");
        Debug.Log($"Restoring jump height from {jumpHeight} to {originalJumpHeight}");

        jumpHeight = originalJumpHeight;
        jumpBoostActive = false;
        jumpBoostMultiplier = 1f;

        Debug.Log("Jump boost ended!");
    }

    // PUBLIC METHOD - Check if boost is active (for UI)
    public bool IsJumpBoostActive()
    {
        return jumpBoostActive;
    }

    // PUBLIC METHOD - Get remaining boost time (for UI)
    public float GetBoostTimeRemaining()
    {
        if (jumpBoostActive)
            return Mathf.Max(0f, jumpBoostEndTime - Time.time);
        return 0f;
    }

    // Display boost info on screen
    private void OnGUI()
    {
        if (jumpBoostActive)
        {
            GUI.Label(new Rect(10, 10, 300, 20), $"JUMP BOOST ACTIVE!");
            GUI.Label(new Rect(10, 30, 300, 20), $"Time left: {GetBoostTimeRemaining():F1}s");
            GUI.Label(new Rect(10, 50, 300, 20), $"Jump height: {jumpHeight:F1} (was {originalJumpHeight})");
            GUI.Label(new Rect(10, 70, 300, 20), $"Multiplier: {jumpBoostMultiplier:F2}x");
        }
    }
}