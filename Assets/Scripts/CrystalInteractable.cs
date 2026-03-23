using UnityEngine;
using UnityEngine.SceneManagement;

public class CrystalInteractable : MonoBehaviour, IInteractable
{
    [SerializeField] string sceneName;
    [SerializeField] LevelSelection levelSelector;
    [SerializeField] int Level;
    [SerializeField] bool isChallengeFinished = false;

    [SerializeField] GameObject Image;

    [Header("Crystal")]
    [SerializeField] private CrystalType crystalType;

    public enum CrystalType
    {
        Red,
        Yellow,
    }

    public void Start()
    {
        levelSelector = GameObject.Find("LevelSelection").GetComponent<LevelSelection>();
        Camera mainCamera = GameObject.Find("Main Camera").GetComponent<Camera>();
        Image.GetComponent<Billboard>().SetCamera(mainCamera);
    }

    public void Interact()
    {
        if (isChallengeFinished)
        {
            MarkCrystalAsCollected();
            levelSelector.SelectedLevelInt(Level);
            levelSelector.LoadScene(sceneName);
        }
    }
    public void StopInteract()
    {

    }
    private void MarkCrystalAsCollected()
    {
        if (GameManager.Instance != null)
        {
            switch (crystalType)
            {
                case CrystalType.Red:
                    GameManager.Instance.SetRedCrystalCollected(true);
                    break;
                case CrystalType.Yellow:
                    GameManager.Instance.SetYellowCrystalCollected(true);
                    break;
            }
        }
    }
    public void  SetChallenge(bool challenge)
    {
       isChallengeFinished = challenge;
    }
    public void SetTargetGroup(TargetGroupModifier modifier)
    {
        modifier.AddTarget(this.gameObject,0.8f);
        if (isChallengeFinished)
            Image.SetActive(true);
    }
    public void RemoveTargetGroup(TargetGroupModifier modifier)
    {
        modifier.RemoveTarget(this.gameObject);
        if (isChallengeFinished)
            Image.SetActive(false);
    }
    public Transform GetTransform()
    {
        return transform;
    }
}
