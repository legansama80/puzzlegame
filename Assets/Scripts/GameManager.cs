using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int StartingLives = 10;
    public int StartingMoney = 130;

    public int Lives { get; private set; }
    public int Money { get; private set; }
    public int SelectedTowerIndex { get; set; } = -1;
    public bool GameOver { get; private set; }
    public bool Won { get; private set; }

    public event Action<int> OnLivesChanged;
    public event Action<int> OnMoneyChanged;
    public event Action<int> OnSelectedTowerChanged;
    public event Action OnGameOver;
    public event Action OnWin;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Lives = StartingLives;
        Money = StartingMoney;
    }

    public void SelectTower(int index)
    {
        SelectedTowerIndex = SelectedTowerIndex == index ? -1 : index;
        OnSelectedTowerChanged?.Invoke(SelectedTowerIndex);
    }

    public bool CanAfford(int cost) => Money >= cost;

    public bool Spend(int cost)
    {
        if (Money < cost) return false;
        Money -= cost;
        OnMoneyChanged?.Invoke(Money);
        return true;
    }

    public void AddMoney(int amount)
    {
        Money += amount;
        OnMoneyChanged?.Invoke(Money);
    }

    public void LoseLife()
    {
        if (GameOver) return;
        Lives = Mathf.Max(0, Lives - 1);
        OnLivesChanged?.Invoke(Lives);
        if (Lives <= 0) TriggerGameOver();
    }

    public void TriggerGameOver()
    {
        if (GameOver || Won) return;
        GameOver = true;
        OnGameOver?.Invoke();
    }

    public void TriggerWin()
    {
        if (GameOver || Won) return;
        Won = true;
        OnWin?.Invoke();
    }
}
