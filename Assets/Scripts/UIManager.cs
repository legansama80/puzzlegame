using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text LivesText;
    public Text MoneyText;
    public Text WaveText;
    public Button[] TowerButtons;
    public Image[] TowerButtonHighlights;
    public Button SendNowButton;
    public GameObject GameOverPanel;
    public Text GameOverText;
    public WaveManager Wave;

    void Start()
    {
        var gm = GameManager.Instance;
        if (gm != null)
        {
            gm.OnLivesChanged += UpdateLives;
            gm.OnMoneyChanged += UpdateMoney;
            gm.OnSelectedTowerChanged += UpdateSelection;
            gm.OnGameOver += ShowGameOver;
            gm.OnWin += ShowWin;
            UpdateLives(gm.Lives);
            UpdateMoney(gm.Money);
            UpdateSelection(gm.SelectedTowerIndex);
        }

        if (TowerButtons != null)
        {
            for (int i = 0; i < TowerButtons.Length; i++)
            {
                int idx = i;
                if (TowerButtons[i] != null)
                    TowerButtons[i].onClick.AddListener(() => GameManager.Instance?.SelectTower(idx));
            }
        }

        if (SendNowButton != null)
            SendNowButton.onClick.AddListener(() => Wave?.StartWaveNow());

        if (GameOverPanel != null) GameOverPanel.SetActive(false);
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.nKey.wasPressedThisFrame) Wave?.StartWaveNow();
        if (WaveText != null && Wave != null)
        {
            if (Wave.CurrentWave == 0 && Wave.CountdownRemaining > 0f)
                WaveText.text = $"Wave 1/{Wave.TotalWaves}  next in {Mathf.CeilToInt(Wave.CountdownRemaining)}s";
            else
                WaveText.text = $"Wave {Mathf.Max(1, Wave.CurrentWave)}/{Wave.TotalWaves}";
        }
    }

    void UpdateLives(int v) { if (LivesText != null) LivesText.text = $"♥ {v}"; }
    void UpdateMoney(int v) { if (MoneyText != null) MoneyText.text = $"${v}"; }

    void UpdateSelection(int idx)
    {
        if (TowerButtonHighlights == null) return;
        for (int i = 0; i < TowerButtonHighlights.Length; i++)
        {
            if (TowerButtonHighlights[i] != null)
                TowerButtonHighlights[i].enabled = (i == idx);
        }
    }

    void ShowGameOver()
    {
        if (GameOverPanel != null) GameOverPanel.SetActive(true);
        if (GameOverText != null) GameOverText.text = "GAME OVER";
    }

    void ShowWin()
    {
        if (GameOverPanel != null) GameOverPanel.SetActive(true);
        if (GameOverText != null) GameOverText.text = "YOU WON!";
    }
}
