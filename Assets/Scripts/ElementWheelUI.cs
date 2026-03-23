using UnityEngine;
using UnityEngine.UI;

public class ElementWheelUI : MonoBehaviour
{
    [SerializeField] private GameObject selectionCircle;
    [SerializeField] private Transform fireIconTransform;
    [SerializeField] private Transform lightningIconTransform;
    [SerializeField] private Transform iceIconTransform;
    [SerializeField] private Transform earthIconTransform;
    [SerializeField] private PlayerMovement player;

    private PlayerMovement.ElementType lastElement;
    private RectTransform circleRectTransform;

    private void Start()
    {
        // Récupérer le RectTransform du cercle
        if (selectionCircle != null)
        {
            circleRectTransform = selectionCircle.GetComponent<RectTransform>();
        }

        // Trouver le joueur si pas assigné
        if (player == null)
        {
            player = FindObjectOfType<PlayerMovement>();
        }

        // Initialiser la position
        if (player != null)
        {
            lastElement = player.GetCurrentElement();
            UpdateCirclePosition(lastElement);
        }
        else
        {
            Debug.LogError("PlayerMovement introuvable !");
        }
    }

    private void Update()
    {
        if (player == null) return;

        PlayerMovement.ElementType currentElement = player.GetCurrentElement();

        if (currentElement != lastElement)
        {
            Debug.Log($"Changement d'élément: {lastElement} -> {currentElement}"); 
            UpdateCirclePosition(currentElement);
            lastElement = currentElement;
        }
    }

    private void UpdateCirclePosition(PlayerMovement.ElementType element)
    {
        RectTransform targetRectTransform = null;

        switch (element)
        {
            case PlayerMovement.ElementType.Fire:
                targetRectTransform = fireIconTransform.GetComponent<RectTransform>();
                break;
            case PlayerMovement.ElementType.Lightning:
                targetRectTransform = lightningIconTransform.GetComponent<RectTransform>();
                break;
            case PlayerMovement.ElementType.Ice:
                targetRectTransform = iceIconTransform.GetComponent<RectTransform>();
                break;
            case PlayerMovement.ElementType.Earth:
                targetRectTransform = earthIconTransform.GetComponent<RectTransform>();
                break;
        }

        if (targetRectTransform != null && circleRectTransform != null)
        {
            circleRectTransform.anchoredPosition = targetRectTransform.anchoredPosition;
            Debug.Log($"Position du cercle mise à jour: {circleRectTransform.anchoredPosition}");
        }
    }
}