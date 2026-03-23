using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string sceneName;
    [SerializeField] LevelSelection levelSelector;
    [SerializeField] int Level;
    [SerializeField] GameObject Canvas;
    public void Interact()
    {
        levelSelector.SelectedLevelInt(Level);
        levelSelector.LoadScene(sceneName);
    }
    public void StopInteract()
    {

    }
    public void SetTargetGroup(TargetGroupModifier modifier)
    {
        modifier.AddTarget(this.gameObject, 0.8f);
        Canvas.SetActive(true);
    }
    public void RemoveTargetGroup(TargetGroupModifier modifier)
    {
        modifier.RemoveTarget(this.gameObject);
        Canvas.SetActive(false);
    }
    public Transform GetTransform()
    {
        return transform;
    }
}
