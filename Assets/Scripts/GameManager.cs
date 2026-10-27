using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// GameManager ties all separate systems together. Use GameManager.Singleton for access
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Singleton;

    [SerializeField] private PathnodesVisualizer Path;
    [SerializeField] private Cake cake;
    [SerializeField] private PhysicsEnemy PEnemy;
    [SerializeField] private int EnemyCounter = 0;

    [SerializeField] public int WaveCounter = 0;
    [SerializeField] private bool HasGameStarted = false;
    [SerializeField] public bool HasGameEnded = false;
    private List<Wave> Waves = new List<Wave>();
    [SerializeField] private int CurrentCash = 0;
    [SerializeField] private GameObject EndScreen;
    [SerializeField] private GameObject WinScreen;
    [SerializeField] private TextMeshProUGUI waveAnnouncer;
    [SerializeField] private List<GameObject> TurretPlacements = new List<GameObject>();
    public bool ShowPlacements;
    [Header("Settings")]
    [SerializeField] private float WaveInterval = 5;
    [SerializeField] private float spawnInterval = 0.5f;
    private float waveTimer = 0;
    public PlayerController LocalPlayer;
    public PlayerInventory Inventory;
    public BasicHud HUD;


    void Awake()
    {
        Singleton = this;
        Inventory = GetComponent<PlayerInventory>();
    }

    private void Start()
    {
        AddWave("First", 1);
        AddWave("Second", 40);
        AddWave("Third", 80);
        AddWave("Fourth", 200);
        AddWave("Fifrth", 1000);
        ShowTurretPlacements(false);
    }


    void Update()
    {
        if (HasGameStarted && !HasGameEnded)
        {
            if (waveTimer > WaveInterval)
            {
                waveAnnouncer.gameObject.SetActive(false);
                if (Waves[WaveCounter].IsStarted)
                {
                    Waves[WaveCounter].Update(Time.deltaTime);
                    if (Waves[WaveCounter].IsFinished)
                    {
                        WaveCounter++;
                        waveTimer = 0;
                        if (WaveCounter == Waves.Count)
                        {
                            WinGame();
                            Debug.Log("Game won!");
                        }
                    }
                }
                else Waves[WaveCounter].Start();
            }
            else
            {
                waveAnnouncer.gameObject.SetActive(true);
                waveAnnouncer.text = $"Next wave in {(int)(WaveInterval - waveTimer)} seconds...";
                waveTimer += Time.deltaTime;
            }
        }
    }

    void AddWave(string name, int enemies)
    {
        Waves.Add(new Wave(name, enemies, Path.GetNodes()[0]));
    }

    public void AddCash(int amount)
    {
        CurrentCash += amount;
        if (amount > 0)
            PlayMoneyGetSound();
    }

    public int GetCash()
    {
        return CurrentCash;
    }

    public void ReachedEnd(PhysicsEnemy enemy)
    {
        cake.DealDamage(enemy.CurrentHealth);
        if (cake.HP <= 0)
            EndGame();
    }

    void EndGame()
    {
        HasGameEnded = true;
        Instantiate(EndScreen);
        Time.timeScale = 0.01f;
    }

    void WinGame()
    {
        HasGameEnded = true;
        Instantiate(WinScreen);
    }

    public void ShowTurretPlacements(bool show)
    {
        foreach (var p in TurretPlacements)
            p.SetActive(show);
        ShowPlacements = show;
    }

    public PhysicsEnemy[] GetEnemies()
    {
        var enemies = new List<PhysicsEnemy>();
        foreach(var e in Waves[WaveCounter].Enemies)
        {
            if(e != null && !e.IsDead && !e.Finished)
                enemies.Add(e);
        }
        return enemies.ToArray();
    }

    public Vector3[] GetNodes()
    {
        return Path.GetNodes();
    }

    public Wave GetWave()
    {
        return Waves[WaveCounter];
    }

    public float GetSpawnInterval()
    {
        return spawnInterval;
    }

    [System.Serializable]
    public class Wave
    {
        static uint runningID = 0;
        public string DebugName;
        public uint ID;
        public bool IsFinished;
        public bool SpawningFinished;
        public bool IsStarted;
        public int EnemyCount;
        public List<PhysicsEnemy> Enemies = new List<PhysicsEnemy>();
        public Vector3 SpawnPos;

        public int counter = 0;
        private float timer = 0;

        public Wave(string name, int enemyCount, Vector3 pos)
        {
            DebugName = name;
            ID = runningID;
            runningID++;
            IsFinished = false;
            IsStarted = false;
            SpawningFinished = false;
            EnemyCount = enemyCount;
            SpawnPos = pos;
        }

        public void Update(float dt)
        {
            if (!SpawningFinished)
            {
                timer += dt;
                if(timer >= Singleton.GetSpawnInterval())
                {
                    SpawnNext();
                    timer = 0;
                }
            }
            else
            {
                int num = 0;
                foreach (PhysicsEnemy enemy in Enemies)
                {
                    if (enemy != null && !enemy.IsDead && !enemy.Finished)
                    {
                        num++;
                    }
                }
                Singleton.EnemyCounter = num;
                if (num <= 0)
                {
                    IsFinished = true;
                }
            }
            //Update huds
            Singleton.HUD.UpdateAll();
        }

        public void Start()
        {
            IsStarted = true;
        }

        public void Finish()
        {
            IsFinished = true;
        }

        void SpawnNext()
        {
            var enemy = Instantiate(Singleton.PEnemy, Singleton.transform);
            enemy.transform.position = Singleton.Path.GetNodes()[0];
            enemy.Nodes = Singleton.Path;
            Enemies.Add(enemy);
            counter++;
            if (counter >= EnemyCount)
                SpawningFinished = true;
        }
    }

    //SOUNDS
    public void PlayButtonSound()
    {
        Debug.Log("Button sound");
        SoundManager.soundName = "button";
        SoundManager.playSound = true;
        
    }
    public void PlayMoneyGetSound()
    {
        Debug.Log("Coin sound");
        SoundManager.soundName = "coin";
        SoundManager.playSound = true;
    }
}
