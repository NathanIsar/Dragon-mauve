using System.Collections.Generic;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class NPCInteraction : MonoBehaviour
{
    [SerializeField] float detectionRange = 0.2f;
    [SerializeField] InputActionReference _InteractInput;

    [SerializeField] TargetGroupModifier _modifier;
    [SerializeField] CamSwitcher camSwitcher;

    IInteractable previousTarget;
    IInteractable currentTarget;
    bool isInteracting = false;

    //[SerializeField] TextMeshProUGUI m_text;

    private string m_InteractHelpText;
    private string m_QuitInteractHelpText;

    private const string kInteractHelpTextFormat = "Press {interact} to interact";
    private const string kQuitInteractHelpTextFormat = "Press {interact} to quit the interaction";



    void Start()
    {
        _InteractInput.action.Enable();
        _InteractInput.action.started += OnInteract;

        camSwitcher = GameObject.Find("CamSwitch").GetComponent<CamSwitcher>();
        _modifier = GameObject.Find("Target Group").GetComponent<TargetGroupModifier>();
    }

    private void OnDestroy()
    {
        _InteractInput.action.started -= OnInteract;
    }

    void FindClosestInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRange);

        currentTarget = null;
        float closest = Mathf.Infinity;

        foreach (var hit in hits)
        {
            if (hit.TryGetComponent(out IInteractable interactable))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);

                if (dist < closest)
                {
                    closest = dist;
                    currentTarget = interactable;
                }
            }
        }
    }

    void OnInteract(InputAction.CallbackContext ctx)
    {
        if (currentTarget == null) return;

        if (!isInteracting)
        {
            currentTarget.Interact();
        }

        isInteracting = false;
        currentTarget.StopInteract();
    }
    void Update()
    {
        FindClosestInteractable();

        // ENTER RANGE
        if (currentTarget != null && previousTarget == null)
        {
            // We have just entered an interactable's range
            currentTarget.SetTargetGroup(_modifier);
            camSwitcher.NextCamera();
            //_modifier.AddTarget(NPC,1f);
        }

        // EXIT RANGE
        if (currentTarget == null && previousTarget != null)
        {
            // We have just left range of the previous interactable
            previousTarget.RemoveTargetGroup(_modifier);
            camSwitcher.PreviousCamera();
        }

        previousTarget = currentTarget;
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
