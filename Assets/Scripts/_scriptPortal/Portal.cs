using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private int portalNumber; 

    private bool hasPassed = false;

    void Start()
    {
     
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasPassed)
        {
            PortalManager.Instance.PlayerPassedThroughPortal(portalNumber);
            hasPassed = true;

          
        }
    }

    public void ResetPortal()
    {
        hasPassed = false;
    }

    public int GetPortalNumber()
    {
        return portalNumber;
    }

    public void SetPortalIndex(int index)
    {
        portalNumber = index;
    }
}