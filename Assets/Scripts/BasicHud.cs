using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasicHud : MonoBehaviour
{
    [SerializeField] private Button freeCashButton;
    [SerializeField] private TextMeshProUGUI cashDisplay;
    [SerializeField] private TextMeshProUGUI enemyDisplay;
    [SerializeField] private TextMeshProUGUI waveDisplay;
    [SerializeField] private TextMeshProUGUI aliveDisplay;

    private void Start()
    {
        GameManager.Singleton.HUD = this;
        freeCashButton.onClick.AddListener(() => { GameManager.Singleton.AddCash(1000); });
    }

    private void FixedUpdate()
    {
        UpdateCash();
    }

    public void UpdateCash()
    {
        cashDisplay.text = "" + GameManager.Singleton.GetCash();
    }

    public void UpdateWave()
    {
        waveDisplay.text = $"Wave: {GameManager.Singleton.WaveCounter + 1}/{GameManager.Singleton.GetWaveCount()}";
    }

    public void UpdateEnemies()
    {
        aliveDisplay.text = $"Alive: {GameManager.Singleton.GetEnemies().Length}";
        enemyDisplay.text = $"Enemies: {GameManager.Singleton.GetWave().counter}/{GameManager.Singleton.GetWave().EnemyCount}";
    }

    public void UpdateAll()
    {
        UpdateCash();
        UpdateWave();
        UpdateEnemies();
    }
}
