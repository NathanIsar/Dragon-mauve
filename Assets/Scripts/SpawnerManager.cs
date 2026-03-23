using UnityEngine;
using System.Collections.Generic;

public class SingleSpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    [SerializeField] Transform player;
    [SerializeField] GameObject enemyPrefab;

    [Tooltip("How close the player needs to be for this spawner to begin working.")]
    [SerializeField] float detectionRange = 10f;

    [Tooltip("Cooldown between spawns")]
    [SerializeField] float maxCooldown = 5f;

    [Tooltip("Maximum enemies this spawner will spawn in total")]
    [SerializeField] int spawnLimit = 6;

    private float cooldown = 0f;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private bool spawnerFinished = false;   // Set true when spawner has spawned all enemies AND they are all dead

    public System.Action<SingleSpawner> OnSpawnerFinished;

    void Update()
    {
        if (spawnerFinished) return;

        CleanEnemyList();
        if (activeEnemies.Count == 0 && spawnLimit == 0)
        {
            spawnerFinished = true;
            OnSpawnerFinished?.Invoke(this);
            return;
        }


        // Spawn logic
        cooldown += Time.deltaTime;
        if (cooldown >= maxCooldown && spawnLimit > 0)
        {
            GameObject newEnemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
            newEnemy.SetActive(true);
            activeEnemies.Add(newEnemy);

            spawnLimit--;
            cooldown = 0f;
        }
    }

    private void CleanEnemyList()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (activeEnemies[i] == null)
                activeEnemies.RemoveAt(i);
        }
    }
}
