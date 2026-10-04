using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Singleton;

    public PathnodesVisualizer Path;
    public PhysicsEnemy PEnemy;
    public int EnemyCounter = 0;

    public int WaveCounter = 0;
    public bool HasGameStarted = false;
    private List<Wave> Waves = new List<Wave>();
    [Header("Settings")]
    public float WaveInterval = 5;
    private float waveTimer = 0;

    void Awake()
    {
        Singleton = this;
    }

    private void Start()
    {
        AddWave("First", 1);
        AddWave("Second", 40);
        AddWave("Third", 80);
        AddWave("Fourth", 200);
    }


    void Update()
    {
        if (HasGameStarted)
        {
            if (waveTimer > WaveInterval)
            {
                if (Waves[WaveCounter].IsStarted)
                {
                    Waves[WaveCounter].Update(Time.deltaTime);
                    if (Waves[WaveCounter].IsFinished)
                    {
                        WaveCounter++;
                        waveTimer = 0;
                    }
                }
                else Waves[WaveCounter].Start();
            }
            else waveTimer += Time.deltaTime;
        }
    }

    void AddWave(string name, int enemies)
    {
        Waves.Add(new Wave(name, enemies, Path.GetNodes()[0]));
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

        private int counter = 0;
        private float timer = 0;
        private float spawnInterval = 0.5f;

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
                if(timer >= spawnInterval)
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
}
