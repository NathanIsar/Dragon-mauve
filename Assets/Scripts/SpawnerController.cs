using UnityEngine;

public class ChallengeController : MonoBehaviour
{
    [SerializeField] private SingleSpawner[] spawners;
    [SerializeField] private CrystalInteractable crystal;

    private int finishedSpawners = 0;

    void Start()
    {
        foreach (var spawner in spawners)
        {
            spawner.OnSpawnerFinished += HandleSpawnerFinished;
        }
    }

    private void HandleSpawnerFinished(SingleSpawner spawner)
    {
        finishedSpawners++;

        if (finishedSpawners >= spawners.Length)
        {
            // ALL spawners are cleared
            crystal.SetChallenge(true);
        }
    }
}
