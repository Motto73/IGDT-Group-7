using System.Collections.Generic;
using UnityEngine;
using static GambaScene;

public class GambaMachine : MonoBehaviour
{
    public GambaScene.Rarity rarity;

    public static List<GambaMachine> uncs = new List<GambaMachine>();
    public static List<GambaMachine> rares = new List<GambaMachine>();
    public static List<GambaMachine> epics = new List<GambaMachine>();
    public static List<GambaMachine> legs = new List<GambaMachine>();

    public AnimationCurve anim_unc;
    public AnimationCurve anim_rare;
    public AnimationCurve anim_epic;
    public AnimationCurve anim_leg;

    public Renderer flashThis;
    Material displayMat;
    AnimationCurve chosenAnim;

    private void Awake()
    {
        if (rarity == Rarity.Uncommon) uncs.Add(this);
        if (rarity == Rarity.Rare) rares.Add(this);
        if (rarity == Rarity.Epic) epics.Add(this);
        if (rarity == Rarity.Legendary) legs.Add(this);
        displayMat = flashThis.material;
    }

    public void Interact()
    {
        var gamba = GambaScene.GetGamba(rarity);
        if (gamba.CanRoll())
        {
            gamba.SetAudioSourceButBad(transform.position);
            gamba.Roll();
        }
        if(gamba.IsWaiting())
            gamba.TryEquip();
    }

    float idktimer = 0;

    public void SetFlashing(Rarity prize)
    {
        idktimer = 0;

        var anim = anim_unc;

        if (prize == Rarity.Rare) anim = anim_rare;
        if (prize == Rarity.Epic) anim = anim_epic;
        if (prize == Rarity.Legendary) anim = anim_leg;

        chosenAnim = anim;
    }

    public static void FlashSignal(Rarity rar, Rarity prize)
    {
        var collection = uncs;
        if (rar == Rarity.Rare) collection = rares;
        if (rar == Rarity.Epic) collection = epics;
        if (rar == Rarity.Legendary) collection = legs;
        foreach(var item in collection)
            if (item != null) item.SetFlashing(prize);
    }

    private void Update()
    {
        idktimer = Mathf.Clamp01(idktimer + Time.deltaTime);
        if(chosenAnim != null)
        {
            displayMat.SetFloat("_Boost", 2 + chosenAnim.Evaluate(idktimer));
        }
    }
}
