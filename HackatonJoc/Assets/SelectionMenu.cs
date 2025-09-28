using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SelectionMenu : MonoBehaviour
{
    [Header("UI References")]
    public GameObject selectionPanel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI option1Text;
    public TextMeshProUGUI option2Text;

    [Header("Selection Settings")]
    public KeyCode option1Key = KeyCode.F;
    public KeyCode option2Key = KeyCode.G;

    private bool menuActive = false;

    void Start()
    {
        // Hide the menu at start
        HideMenu();
    }

    void Update()
    {
        // Only listen for input when menu is active
        if (menuActive)
        {
            HandleMenuInput();
        }
    }

    public void ShowMenu()
    {
        selectionPanel.SetActive(true);
        menuActive = true;

        // Pause the game and unlock cursor
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Highlight default option
        HighlightOption1();
    }

    public void HideMenu()
    {
        selectionPanel.SetActive(false);
        menuActive = false;

        // Resume the game and lock cursor
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void HandleMenuInput()
    {
        if (Input.GetKeyDown(option1Key))
        {
            SelectOption1();
        }
        else if (Input.GetKeyDown(option2Key))
        {
            SelectOption2();
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideMenu();
        }

        // Visual feedback for hovering over options
        if (Input.GetKey(option1Key))
        {
            HighlightOption1();
        }
        else if (Input.GetKey(option2Key))
        {
            HighlightOption2();
        }
    }

    void HighlightOption1()
    {
        option1Text.color = Color.yellow;
        option2Text.color = new Color(0.68f, 0.85f, 0.9f); // Light blue
    }

    void HighlightOption2()
    {
        option1Text.color = new Color(0.68f, 0.85f, 0.9f); // Light blue
        option2Text.color = Color.yellow;
    }

    void SelectOption1()
    {
        Debug.Log("Ending 1 Selected: Rămâi cu bătrânul pe insulă și păstrezi comoara");

        // Add your ending 1 logic here
        StartEnding1();
    }

    void SelectOption2()
    {
        Debug.Log("Ending 2 Selected: Renunți la comoară dar îți vezi din nou familia");

        // Add your ending 2 logic here
        StartEnding2();
    }

    void StartEnding1()
    {
        // Example: Load ending 1 scene
        // SceneManager.LoadScene("Ending1Scene");

        // Or trigger ending 1 events
        GameManager.Instance?.TriggerEnding1();

        HideMenu();
    }

    void StartEnding2()
    {
        // Example: Load ending 2 scene
        // SceneManager.LoadScene("Ending2Scene");

        // Or trigger ending 2 events
        GameManager.Instance?.TriggerEnding2();

        HideMenu();
    }
}