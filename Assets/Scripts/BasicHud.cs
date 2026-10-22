using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasicHud : MonoBehaviour
{
    [SerializeField] private Button freeCashButton;
    [SerializeField] private TextMeshProUGUI cashDisplay;
    [SerializeField] private TextMeshProUGUI enemyDisplay;
    [SerializeField] private TextMeshProUGUI waveDisplay;

    private void Start()
    {
        GameManager.Singleton.HUD = this;
        freeCashButton.onClick.AddListener(() => { GameManager.Singleton.AddCash(1000); });
    }

    public void UpdateCash()
    {
        cashDisplay.text = "Cash: $" + GameManager.Singleton.GetCash();
    }

    public void UpdateWave()
    {
        waveDisplay.text = "Wave: " + GameManager.Singleton.WaveCounter;
    }

    public void UpdateEnemies()
    {
        enemyDisplay.text = $"Enemies: {GameManager.Singleton.GetEnemies().Length}/{GameManager.Singleton.GetWave().EnemyCount}";
    }

    public void UpdateAll()
    {
        UpdateCash();
        UpdateWave();
        UpdateEnemies();
    }
}
