using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PortalManager : MonoBehaviour
{
    public static PortalManager Instance;

    [SerializeField] private Portal[] portals;
    [SerializeField] private TextMeshProUGUI uiText;
    [SerializeField] private TargetGroupModifier targetGroup;
    [SerializeField] private Transform player;
    [SerializeField] private GameObject YellowCristal;

    private HashSet<int> passedPortals = new HashSet<int>();
    private int totalPortals;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        totalPortals = portals.Length;
        // Initialiser tous les portails
        for (int i = 0; i < portals.Length; i++)
        {
            if (portals[i] != null)
            {
                portals[i].SetPortalIndex(i);

                targetGroup.RemoveTarget(portals[i].gameObject);
                targetGroup.AddTarget(portals[0].gameObject, 0f);
                targetGroup.AddTarget(portals[1].gameObject, 0f);
                targetGroup.AddTarget(portals[2].gameObject, 0f);
                targetGroup.AddTarget(portals[3].gameObject, 0f);
                targetGroup.AddTarget(portals[4].gameObject, 0f);
                targetGroup.AddTarget(portals[5].gameObject, 0.8f);
                targetGroup.AddTarget(portals[6].gameObject, 0.8f);
                targetGroup.AddTarget(portals[7].gameObject, 0.8f);
                targetGroup.AddTarget(portals[8].gameObject, 0.8f);
                targetGroup.AddTarget(portals[9].gameObject, 0.8f);
                targetGroup.AddTarget(portals[10].gameObject, 0.8f);
                targetGroup.AddTarget(portals[11].gameObject, 0.8f);

                Debug.Log($"START - Portail {i} initialisé à 0.01");
            }
        }

        if (player != null)
        {
            targetGroup.AddTarget(player.gameObject, 1f);
        }

        UpdateUI();

    }

    public void PlayerPassedThroughPortal(int portalNumber)
    {
        if (portalNumber < 0 || portalNumber >= portals.Length || portals[portalNumber] == null)
        {
            return;
        }

        if (!passedPortals.Contains(portalNumber))
        {
            passedPortals.Add(portalNumber);

            Debug.Log($"Portail {portalNumber} franchi ! ({passedPortals.Count}/{totalPortals})");
            UpdateUI();

            // Retirer complètement
            targetGroup.RemoveTarget(portals[portalNumber].gameObject);

            if (passedPortals.Count >= totalPortals)
            {
                ChallengeCompleted();
            }
        }
    }

    void UpdateUI()
    {
        if (uiText != null)
        {
            uiText.text = $"Portails: {passedPortals.Count}/{totalPortals}";
        }
    }

    void ChallengeCompleted()
    {
        Debug.Log("DÉFI RÉUSSI !");

        if (uiText != null)
        {
            uiText.text = "DÉFI RÉUSSI !";
        }

        foreach (Portal portal in portals)
        {
            if (portal != null)
            {
                targetGroup.RemoveTarget(portal.gameObject);
            }
        }
         GameObject crystal = Instantiate(YellowCristal, new Vector3(-2, 100.50f, 0), Quaternion.identity);
         crystal.GetComponent<CrystalInteractable>().SetChallenge(true);
    }

    public void ResetChallenge()
    {
        passedPortals.Clear();

        foreach (Portal portal in portals)
        {
            if (portal != null)
            {
                portal.ResetPortal();
                targetGroup.RemoveTarget(portal.gameObject);
                targetGroup.AddTarget(portal.gameObject, 0.01f);
            }
        }

        UpdateUI();
    }
}