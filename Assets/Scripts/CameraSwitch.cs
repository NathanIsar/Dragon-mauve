using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class CamSwitcher : MonoBehaviour
{
    List<CinemachineCamera> allCams;

    CinemachineCamera activeCam;

    [SerializeField] CinemachineCamera followCam;
    [SerializeField] CinemachineCamera interactCam;

    private void Awake()
    {
        if (allCams == null || allCams.Count == 0)
        {
            allCams = new List<CinemachineCamera> { followCam, interactCam };
            activeCam = followCam;
        }
    }

    public void SwitchToCam(int cam)
    {
        if (cam < 0 || cam >= allCams.Count)
        {
            Debug.LogWarning("Invalid camera index.");
            return;
        }

        if (allCams[cam] == activeCam)
        {
            Debug.Log("New Cam is Active Cam!");
            return;
        }

        activeCam.Priority = 0;
        allCams[cam].Priority = 1;
        activeCam = allCams[cam];

        Debug.Log("Swapped to " + activeCam);
    }


    public void SwitchToCam(CinemachineCamera targetCam)
    {
        int index = allCams.IndexOf(targetCam);
        if (index == -1)
        {
            Debug.LogWarning("Camera not found.");
            return;
        }

        SwitchToCam(index);
    }

    public void NextCamera()
    {
        int next = (allCams.IndexOf(activeCam) + 1) % allCams.Count;
        SwitchToCam(next);
    }

    public void PreviousCamera()
    {
        int prev = (allCams.IndexOf(activeCam) - 1 + allCams.Count) % allCams.Count;
        SwitchToCam(prev);
    }

    private void OnDrawGizmos()
    {
        if (activeCam != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(activeCam.transform.position, 0.5f);
        }
    }
}