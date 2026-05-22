using System;
using TMPro;
using UnityEngine;

public class WalletManager : MonoBehaviour
{
    public static WalletManager instance;

    public float balance { get; private set; }
    public float incomeRate { get; private set; }
    public int upgradeCost { get; private set; } = 50;

    [SerializeField] private TextMeshProUGUI balanceText;
    private string format = "{0}$";

    public event Action OnBalanceChanged;

    private float timer;
    private bool isRunning;

    public void StartIncome()
    {
        incomeRate = 5f;
        isRunning = true;
    }

    public void StopIncome()
    {
        isRunning = false;
    }

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        UpdateText();
    }

    private void Update()
    {
        if (!isRunning) return;

        timer += Time.deltaTime;
        if (timer >= 1f)
        {
            timer -= 1f;
            balance += incomeRate;
            OnBalanceChanged?.Invoke();
            UpdateText();
        }
    }

    public bool TryUpgrade()
    {
        if (balance < upgradeCost) return false;

        balance -= upgradeCost;
        incomeRate += 3f;
        upgradeCost = (int)(upgradeCost * 2f);
        OnBalanceChanged?.Invoke();
        UpdateText();
        return true;
    }

    public bool TryDeduct(int amount)
    {
        if (balance < amount) return false;
        balance -= amount;
        OnBalanceChanged?.Invoke();
        UpdateText();
        return true;
    }

    public bool CanAfford(int cost) => balance >= cost;

    public void AddBalance(float amount)
    {
        balance += amount;
        OnBalanceChanged?.Invoke();
        UpdateText();
    }

    private void UpdateText()
    {
        if (balanceText == null) return;
        balanceText.text = string.Format(format, (int)balance);
    }
}
