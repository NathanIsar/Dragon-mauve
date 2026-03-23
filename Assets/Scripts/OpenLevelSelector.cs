using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class OpenLevelSelector : MonoBehaviour
{
    [SerializeField] string sceneName;
    [SerializeField] LoadSceneMode loadMode;

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (!scene.isLoaded)
            {
                SceneManager.LoadScene(sceneName, loadMode);
            }
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            if (scene.isLoaded)
            {
                SceneManager.UnloadSceneAsync(scene);
            }
        }
    }
}


