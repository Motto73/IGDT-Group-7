using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveObject", menuName = "Scriptable Objects/WaveObject")]
[System.Serializable]
public class WaveObject : ScriptableObject
{
    public List<Group> Groups = new List<Group>();

    [System.Serializable]
    public class Group
    {
        public int Count;
        public PhysicsEnemy Enemy;
    }
}
