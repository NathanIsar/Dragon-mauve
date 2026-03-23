using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class RespawnManager : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject respawnLocation;
    [Header("Scene Settings")]
    [SerializeField] private string levelSceneName;

    public void Start()
    {
    }

    private void Update()
    {
      
    }
    public void RespawnPlayer()
    {
        player.transform.position = respawnLocation.transform.position;
        player.transform.rotation = respawnLocation.transform.rotation;

    }

    public IEnumerator RespawnObj()
    {
        AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(levelSceneName);
        while (!unloadOp.isDone)
            yield return null;

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(levelSceneName, LoadSceneMode.Additive);
        while (!loadOp.isDone)
            yield return null;

        Scene newScene = SceneManager.GetSceneByName(levelSceneName);
        if (newScene.IsValid())
        {
            SceneManager.MoveGameObjectToScene(player, newScene);
            SceneManager.SetActiveScene(newScene);
        }

    }
}
