using UnityEngine;

public interface IInteractable
{
    void Interact();
    void StopInteract();

    void SetTargetGroup(TargetGroupModifier modifier);

    void RemoveTargetGroup(TargetGroupModifier modifier);
    Transform GetTransform();   // helpful for distance checking or camera focus
}

