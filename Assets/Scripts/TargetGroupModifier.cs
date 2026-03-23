using System;
using Unity.Cinemachine;
using UnityEngine;

public class TargetGroupModifier : MonoBehaviour
{
    [SerializeField] CinemachineTargetGroup targetGroup;

    public void AddTarget(GameObject npcTarget, float w)
    {
        if (npcTarget == null) return;
        if (targetGroup.FindMember(npcTarget.transform) != -1) return;
        CinemachineTargetGroup.Target AddedTarget = new();
        AddedTarget.Object = npcTarget.transform;
        targetGroup.AddMember(npcTarget.transform, w, 1f);
    }

    public void ClearTargets()
    {
        targetGroup.Targets.Clear();
    }

    public void RemoveTargetAt(int targetIndex)
    {
        if (targetIndex < 0 || targetIndex >= targetGroup.Targets.Count) return;
        targetGroup.Targets.RemoveAt(targetIndex);
    }
    public void RemoveTarget(GameObject target)
    {
        if (target == null) return;

        Transform targetTransform = target.transform;

        for (int i = targetGroup.Targets.Count - 1; i >= 0; i--)
        {
            if (targetGroup.Targets[i].Object == targetTransform)
            {
                targetGroup.Targets.RemoveAt(i);
                return; // remove only once
            }
        }
    }
}