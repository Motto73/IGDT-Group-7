using UnityEngine;

public class GambaMachine : MonoBehaviour
{
    public GambaScene.Rarity rarity;

    public void Interact()
    {
        var gamba = GambaScene.GetGamba(rarity);
        if (gamba.CanRoll())
            gamba.Roll();
        if(gamba.IsWaiting())
            gamba.TryEquip();
    }
}
