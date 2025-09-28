using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    // Singleton (so only one manager exists)
    public static CheckpointManager instance;

    private Vector3 lastCheckpoint;

    private void Awake()
    {
        // Make sure there's only one instance
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Default checkpoint = player’s spawn
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            lastCheckpoint = player.transform.position;
        }
    }

    public void SetCheckpoint(Vector3 position)
    {
        lastCheckpoint = position;
        Debug.Log("✅ Checkpoint set at " + position);
    }

    public Vector3 GetCheckpoint()
    {
        return lastCheckpoint;
    }
}
