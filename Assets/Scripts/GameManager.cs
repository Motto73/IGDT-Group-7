using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// GameManager ties all separate systems together. Use GameManager.Singleton for access
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Singleton;

    public PathnodesVisualizer ActivePath;

    [Header("Enemies")]
    [SerializeField] private PhysicsEnemy PEnemy;
    [SerializeField] private PhysicsEnemy e_Small;
    [SerializeField] private PhysicsEnemy e_Medium;
    [SerializeField] private PhysicsEnemy e_Big;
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
        //TODO -- a better way to create waves
        var wave0 = new Wave("First");
        wave0.AddGroup(e_Big, 3);
        wave0.AddGroup(e_Small, 3);
        wave0.AddGroup(e_Medium, 3);
        Addwave(wave0);

        var wave1 = new Wave("Second");
        wave1.AddGroup(e_Medium, 10);
        wave1.AddGroup(e_Small, 5);
        wave1.AddGroup(e_Big, 10);
        wave1.AddGroup(e_Small, 25);
        Addwave(wave1);
        
        var wave2 = new Wave("Third");
        wave2.AddGroup(e_Medium, 10);
        wave2.AddGroup(e_Small, 5);
        wave2.AddGroup(e_Big, 10);
        wave2.AddGroup(e_Small, 25);
        wave2.AddGroup(e_Medium, 10);
        wave2.AddGroup(e_Small, 5);
        wave2.AddGroup(e_Big, 10);
        wave2.AddGroup(e_Small, 25);
        wave2.AddGroup(e_Medium, 10);
        wave2.AddGroup(e_Small, 5);
        wave2.AddGroup(e_Big, 10);
        wave2.AddGroup(e_Small, 25);
        wave2.AddGroup(e_Medium, 10);
        wave2.AddGroup(e_Small, 5);
        wave2.AddGroup(e_Big, 10);
        wave2.AddGroup(e_Small, 25);
        wave2.AddGroup(e_Medium, 10);
        wave2.AddGroup(e_Small, 5);
        wave2.AddGroup(e_Big, 10);
        wave2.AddGroup(e_Small, 25);
        Addwave(wave2);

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


    public void SetPath(PathnodesVisualizer viz)
    {
        ActivePath = viz;
        //TODO separate method to set path and to complete side objectives.
        //TODO make the objective roll down the path and kill all remaining mobs on it
        //TODO announce that spawn moved
        //TODO maybe custom pathfind for bosses so they cant be killed this way
    }

    void Addwave(Wave wav)
    {
        Waves.Add(wav);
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
        var n = enemy.Nodes;
        n.DealDamage(enemy.CurrentHealth);
        if(n.ObjectiveHealth <= 0)
        {
            if (n.IsFinal)
                EndGame();
            else
            {
                n.Kill();
                ActivePath = n.Next;
            }
        }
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
        return ActivePath.GetNodes();
    }

    public Wave GetWave()
    {
        return Waves[WaveCounter];
    }

    public int GetWaveCount()
    {
        return Waves.Count;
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

        public int counter = 0;
        private float timer = 0;
        private List<PhysicsEnemy> spawnOrder = new List<PhysicsEnemy>();

        public Wave(string name)
        {
            DebugName = name;
            ID = runningID;
            runningID++;
            IsFinished = false;
            IsStarted = false;
            SpawningFinished = false;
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
            var enemy = Instantiate(spawnOrder[counter], Singleton.transform);
            enemy.transform.position = Singleton.ActivePath.GetNodes()[0];
            //Save current nodes, so even if path changes they just stay on their doomed lane
            enemy.Nodes = Singleton.ActivePath;
            Enemies.Add(enemy);
            counter++;
            if (counter >= EnemyCount)
                SpawningFinished = true;
        }

        public void AddGroup(PhysicsEnemy enemyType, int count)
        {
            EnemyCount += count;
            //Ya this is probably ass
            spawnOrder.AddRange(Enumerable.Repeat(enemyType, count));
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
