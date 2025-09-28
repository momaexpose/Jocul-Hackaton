// Portal.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered portal - teleporting to Nivel2");
            SceneManager.LoadScene("Nivel2");
        }
    }
}