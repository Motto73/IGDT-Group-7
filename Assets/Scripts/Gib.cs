using UnityEngine;
using System.Collections.Generic;

public class Gib : MonoBehaviour
{
    [SerializeField] private float explosionForce = 100;
    [SerializeField] private float gibDecayTime = 5;

    private void Start()
    {
        foreach(var gib in GetComponentsInChildren<Giblet>())
        {
            var rb = gib.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce((rb.transform.position - transform.position).normalized * explosionForce);
            gib.Init(gibDecayTime + Random.Range(-1, 1));
        }
        Destroy(gameObject, gibDecayTime + 1);
    }
}
