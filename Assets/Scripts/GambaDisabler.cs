using System.Collections.Generic;
using UnityEngine;

public class GambaDisabler : MonoBehaviour
{
    public float MaxDist = 10f;

    private void FixedUpdate()
    {
        float dist = MaxDist;
        Check(GambaMachine.uncs, GambaScene.Gamba_Uncommon, dist);
        Check(GambaMachine.rares, GambaScene.Gamba_Rare, dist);
        Check(GambaMachine.epics, GambaScene.Gamba_Epic, dist);
        Check(GambaMachine.legs, GambaScene.Gamba_Legendary, dist);
    }

    void Check(List<GambaMachine> ms, GambaScene sc, float d)
    {
        var x = 0;
        foreach (var m in ms)
            if (Vector3.Distance(GameManager.Singleton.LocalPlayer.transform.position, m.transform.position) < 10)
                x++;
        sc.gameObject.SetActive(x > 0);
    }
}
