using UnityEngine;

public class RuneStoneCrystal : MonoBehaviour
{
    [SerializeField] GameObject RedPrefab;
    [SerializeField] GameObject YellowPrefab;

    // Update is called once per frame
    void Update()
    {
        if (GameManager.Instance.RedCrystal == 1)
        {
            RedPrefab.SetActive(true);
        }
        if (GameManager.Instance.YellowCrystal == 1)
        {
            YellowPrefab.SetActive(true);
        }
    }
}
