using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer10Seconds : MonoBehaviour
{
    void Start()
    {
        // Load MainMenu after 10 seconds
        Invoke("LoadMainMenu", 10f);
        Debug.Log("Timer started - MainMenu will load in 10 seconds");
    }

    void LoadMainMenu()
    {
        Debug.Log("Loading MainMenu now!");
        SceneManager.LoadScene("MainMenu");
    }
}