using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// GameManager ties all separate systems together. Use GameManager.Singleton for access
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Singleton;

    public PathnodesVisualizer ActivePath;

    public float GlobalWaveScaler = 1.1f;
    public int StartMoney = 900;
    public int WaveClearBonus = 300;
    public bool IsDebug = false;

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

    [SerializeField] List<WaveObject> WaveObjects = new List<WaveObject>();


    void Awake()
    {
        Singleton = this;
        Inventory = GetComponent<PlayerInventory>();
        CurrentCash = StartMoney;
    }

    private void Start()
    {
        //Collect all wave objects into real waves
        foreach(var w in WaveObjects)
        {
            var nw = new Wave(w.name);
            foreach (var g in w.Groups)
                nw.AddGroup(g.Enemy, g.Count);
            nw.SpeedMult = w.SpawnIntervalMultiplier;
            nw.Description = w.Description;
            Addwave(nw);
        }

        ShowTurretPlacements(false);
    }

    bool fast = false;
    void Update()
    {
        if (Singleton.IsDebug && Keyboard.current.pKey.wasPressedThisFrame)
        {
            fast = !fast;
            Time.timeScale = fast ? 4 : 1;
        }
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
                waveAnnouncer.text = $"Next wave in {(int)(WaveInterval - waveTimer)} seconds...\nWave {WaveCounter + 1}: {Waves[WaveCounter].Description}";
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

    public void AddEnemyLate(PhysicsEnemy e, Vector3 pos, PhysicsEnemy owner)
    {
        var x = Instantiate(e, Singleton.transform);
        x.transform.position = pos;
        x.Nodes = owner.Nodes;
        x.currentNode = owner.currentNode;
        x.Scale(WaveCounter);
        if(owner.Nodes.killed)
            owner.Nodes.doomed.Add(x);
        Waves[WaveCounter].AddEnemyLate(x);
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
        return spawnInterval * Waves[WaveCounter].SpeedMult;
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
        public float SpeedMult;
        public List<PhysicsEnemy> Enemies = new List<PhysicsEnemy>();
        public string Description;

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
                    Singleton.CurrentCash += Singleton.WaveClearBonus;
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

        public void AddEnemyLate(PhysicsEnemy enemy)
        {
            Enemies.Add(enemy);
        }

        void SpawnNext()
        {
            var enemy = Instantiate(spawnOrder[counter], Singleton.transform);
            enemy.transform.position = Singleton.ActivePath.GetNodes()[0];
            //Save current nodes, so even if path changes they just stay on their doomed lane
            enemy.Nodes = Singleton.ActivePath;
            enemy.Scale(Singleton.WaveCounter);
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
