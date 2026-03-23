using UnityEngine;

public class TriggerRespawn : MonoBehaviour
{
    private RespawnManager respawnManager;

    private void Start()
    {
        respawnManager = FindAnyObjectByType<RespawnManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            respawnManager.RespawnPlayer();
        }
    }
}
