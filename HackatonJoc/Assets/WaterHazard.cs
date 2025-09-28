using UnityEngine;

public class WaterHazard : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damageAmount = 20f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Deal damage to player first
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(damageAmount);
                Debug.Log($"💧 Water damage: -{damageAmount} HP. Current health: {playerStats.currentHealth}");
            }
            else
            {
                Debug.LogWarning("Player doesn't have PlayerStats component!");
            }

            // Then respawn player at checkpoint
            Vector3 respawnPoint = CheckpointManager.instance.GetCheckpoint();
            CharacterController cc = other.GetComponent<CharacterController>();

            if (cc != null)
            {
                cc.enabled = false; // disable before teleport
            }

            other.transform.position = respawnPoint;

            if (cc != null)
            {
                cc.enabled = true; // re-enable after teleport
            }

            Debug.Log("💧 Player respawned at " + respawnPoint);
        }
    }
}