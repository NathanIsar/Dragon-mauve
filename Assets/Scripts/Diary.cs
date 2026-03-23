using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Diary : MonoBehaviour
{
    [Header("Diary Settings")]
    [SerializeField] private TextMeshProUGUI redCristalText;
    [SerializeField] private TextMeshProUGUI YellowCristalText;
    //[SerializeField] private TextMeshProUGUI OrangeCristalText;
    [Header("Input Action References")]
    [SerializeField] private InputActionReference openDiaryAction;
    [SerializeField] private InputActionReference closeDiaryAction;
    [SerializeField] private GameObject Canvas;

    void Start()
    {
        UpdateTexts();
        closeDiaryAction.action.Enable();
        openDiaryAction.action.performed += ctx => OnOpenDiary();
        closeDiaryAction.action.performed += ctx => OnCloseDiary();


    }

    public void UpdateTexts()
    {
        if (GameManager.Instance != null)
        {
            int redCount = GameManager.Instance.IsRedCrystalCollected() ? 1 : 0;
            redCristalText.text = $"Cristal Rouge: {redCount}/1";

            int yellowCount = GameManager.Instance.IsYellowCrystalCollected() ? 1 : 0;
            YellowCristalText.text = $"Cristal Jaune: {yellowCount}/1";
        }
    }

    public void OnOpenDiary()
    {
        UpdateTexts();
        Canvas.SetActive(true);
    }

    public void OnCloseDiary()
    {
        Canvas.SetActive(false);
    }
}