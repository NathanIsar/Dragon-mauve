using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Progression")]
    [SerializeField] int _yellowCrystal = 0;
    [SerializeField] int _redCrystal = 0;
    public int RedCrystal {get => _redCrystal; set => _redCrystal = value;}
    public int YellowCrystal {get => _yellowCrystal; set => _yellowCrystal = value;}


    [SerializeField] string RedCrystalString = "";
    [SerializeField] string YellowCrystalString = "";
    public delegate void CrystalCollectedHandler(bool isRed);
    public event CrystalCollectedHandler OnCrystalCollected;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetYellowCrystalCollected(bool collected)
    {
        _yellowCrystal = collected ? 1 : 0;
        Debug.Log($"Cristal Jaune collect�: {collected}");

        if (collected)
        {
            OnCrystalCollected?.Invoke(false); 
        }
    }

    public void SetRedCrystalCollected(bool collected)
    {
        _redCrystal = collected ? 1 : 0;
        Debug.Log($"Cristal Rouge collect�: {collected}");

        if (collected)
        {
            OnCrystalCollected?.Invoke(true);
        }
    }

    public bool IsYellowCrystalCollected()
    {
        return _yellowCrystal == 1;
    }

    public bool IsRedCrystalCollected()
    {
        return _redCrystal == 1;
    }

    public void ResetProgress()
    {
        _yellowCrystal = 0;
        _redCrystal = 0;
        Debug.Log("Progression r�initialis�e");
    }
}