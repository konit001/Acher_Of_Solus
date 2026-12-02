using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public int CoinCount;
    private int MaxCoinCount = 999;

    [Header("HUD")]
    public TextMeshProUGUI coinHudText;
    [Header("menu UI")]
    public TextMeshProUGUI[] coinMenuText;
    public event System.Action OnCoinChanged;

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        CoinCount = 0;
        UpdateUI();
    }
    public void AddCoin(int amount)
    {
        CoinCount += amount;
        CoinCount = Mathf.Clamp(CoinCount, 0, MaxCoinCount);

        UpdateUI();
        OnCoinChanged?.Invoke();
    }

    public bool HasCoin(int amount)
    {
        return CoinCount >= amount;
    }

    public void SpendCoin(int amount)
    {
        CoinCount = Mathf.Max(0, CoinCount - amount);
        UpdateUI();
        OnCoinChanged?.Invoke();
    }

    private void UpdateUI()
    {
        coinHudText.text = CoinCount.ToString();
        foreach (TextMeshProUGUI menuText in coinMenuText)
        {
            menuText.text = coinHudText.text;
        }
    }
}
