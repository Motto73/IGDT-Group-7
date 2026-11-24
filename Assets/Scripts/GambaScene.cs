using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GambaScene : MonoBehaviour
{
    [SerializeField] private Rarity rarity;
    [SerializeField] private Camera cam;
    [SerializeField] private TextMeshPro moneyText;
    [SerializeField] private List<Turret> turrets = new List<Turret>();
    [SerializeField] private List<AudioClip> sounds = new List<AudioClip>();
    [SerializeField] private List<Gun> guns = new List<Gun>();
    [SerializeField] private int NumSlots = 8;
    [SerializeField] private List<GambaSlot> slots = new List<GambaSlot>();
    [SerializeField] private GambaSlot slotTemplate;
    [SerializeField] private Transform slotsContainer;
    [SerializeField] private Transform slotPos0;
    [SerializeField] private Transform slotPos1;
    [SerializeField] private Transform textPos0;
    [SerializeField] private Transform textPos1;
    [SerializeField] private Transform textPos;
    [SerializeField] private Renderer bgPlane;
    [SerializeField] private AudioClip TickSound;
    [SerializeField] private AudioClip LeverSound;
    [SerializeField] private AnimationCurve animCurve;

    [SerializeField] private float dummyDist = 2f;
    [SerializeField] private float dummySpeed = 2f;
    [SerializeField] private float dummyMaxSpeed = 25f;
    [SerializeField] private float dummyRotate = 5f;
    [SerializeField] private float rollTime = 5;
    public float rollTimer;

    public static GambaScene Gamba_Uncommon;
    public static GambaScene Gamba_Rare;
    public static GambaScene Gamba_Epic;
    public static GambaScene Gamba_Legendary;

    //Keep turret in machine until pulled out
    private Turret result;

    public bool IsRolling {  get; private set; }
    public int Cost = 600;

    string state = "idle";
    GambaSlot chosenSlot;
    Rarity prizeRarity;

    private Vector3 ReallyHackyAndBadWayToDoTheAudioButIKindaDontCareRightNow;

    private void Awake()
    {
        if (rarity == Rarity.Uncommon) Gamba_Uncommon = this;
        if (rarity == Rarity.Rare) Gamba_Rare = this;
        if (rarity == Rarity.Epic) Gamba_Epic = this;
        if (rarity == Rarity.Legendary) Gamba_Legendary = this;

        ResetText();

        var idk = NumSlots * 0.5f * dummyDist;
        for(int i = 0; i < NumSlots;  i++)
        {
            var s = Instantiate(slotTemplate, slotsContainer);
            s.transform.position = slotsContainer.position + new Vector3(-idk + i * dummyDist, 0, 0);
            AddRandomStuff(s);

            slots.Add(s);
        }
    }

    public float statetimer = 0;
    public void Update()
    {
        statetimer = Mathf.Clamp01(statetimer + Time.deltaTime);
        
        var speedmod = 0f;
        var sizemod = 1f;
        if (state == "recenter" || state == "waiting")
            sizemod = 0.5f;
        if (state == "rolling")
        {
            rollTimer -= Time.deltaTime;
            if(rollTimer <= 0)
            {
                IsRolling = false;
                state = "recenter";
                statetimer = 0;
                rollTimer = 0;

                var d = 1000f;
                GambaSlot slot = null;

                foreach(var s in slots)
                {
                    var dist = Vector2.Distance(s.transform.position, slotsContainer.transform.position);
                    if(dist < d)
                    {
                        d = dist;
                        slot = s;
                    }
                }
                chosenSlot = slot;

                if (chosenSlot.IsCashInsteadOfTurret)
                {
                    if (chosenSlot.CashPrize == 0)
                        moneyText.text = $"Wow. You won nothing. Great!";
                    else
                        moneyText.text = $"Collect your prize of {slot.CashPrize} coins!";
                } else if (chosenSlot.IsGun)
                {
                    moneyText.text = $"Collect your {slot.SlotGun.GunName}";
                }
                else
                    moneyText.text = $"Collect your {slot.SlotTurret.GetTotalStars()} star {slot.SlotTurret.TurretName}!";

                GambaMachine.FlashSignal(rarity, chosenSlot.PrizeRarity);
                SoundManager.PlayEffect(GetAudio(chosenSlot.PrizeRarity), ReallyHackyAndBadWayToDoTheAudioButIKindaDontCareRightNow);
            }
            speedmod = Mathf.Pow(Mathf.InverseLerp(0, rollTime, rollTimer), 2) * dummyMaxSpeed;
        }
        if (state == "idle")
            speedmod = 1f;
        if (state == "waiting")
            speedmod = 0f;
        var num = slots.Count;
        var idk = num * 0.5f * dummyDist;
        var spot = slotsContainer.position;

        var speed = -Time.deltaTime * dummySpeed * speedmod;

        if (state == "recenter" && chosenSlot)
        {
            var diff = spot - chosenSlot.transform.position; 
            if(diff.magnitude > 0.01f)
            {
                speed = Mathf.Min(Time.deltaTime * dummySpeed, diff.magnitude) * Mathf.Sign(diff.x);
            }
            else
            {
                state = "waiting";
            }
        }

        //Little anim
        ExtraAnims();


        //Move them around
        for (int i = 0; i < num; i++)
        {
            slots[i].transform.position += new Vector3(speed, 0, 0);
            if (slots[i].transform.position.x < spot.x - idk)
            {
                slots[i].transform.position += new Vector3(idk * 2, 0, 0);
                AddRandomStuff(slots[i]);
                if (state == "rolling")
                    SoundManager.PlayEffect(TickSound, ReallyHackyAndBadWayToDoTheAudioButIKindaDontCareRightNow, 0.25f);
            }
            slots[i].transform.Rotate(new Vector3(0, Time.deltaTime * dummyRotate, 0));
            slots[i].starCenter.LookAt(cam.transform.position, Vector3.up);
            var size = Mathf.Lerp(1,sizemod, animCurve.Evaluate(statetimer) * 2) * Mathf.Lerp(1f, 0.75f, Mathf.Pow(Vector3.Distance(slots[i].transform.position, spot) * 0.5f, 2));
            if ((state == "recenter" || state == "waiting") && slots[i] == chosenSlot)
                size = Mathf.Lerp(1, 1.5f, animCurve.Evaluate(statetimer) * 2);
            slots[i].transform.localScale = new Vector3(size, size, size);
        }

        if(state == "waiting")
        {
            bgPlane.material.SetFloat("_Intensity", 0);
        }
    }

    void AddRandomStuff(GambaSlot slot)
    {
        var r = Random.Range(0, 10);
        if (r < 4)
        {
            var d = turrets[Random.Range(0, turrets.Count)];
            var turret = Instantiate(d, slot.gameObject.transform);
            turret.IsActiveAndRealAndStuff = false;
            turret.Shuffle(rarity);
            slot.SetStuff(turret);
        }
        else if(r < 6)
        {
            //TODO All guns shouldn't have same odds - use rarities
            var g = guns[Random.Range(0, guns.Count)];
            slot.SetStuff(g);
        }
        else
        {
            slot.SetCash(Cost);
        }
    }

    public void SetAudioSourceButBad(Vector3 vec)
    {
        ReallyHackyAndBadWayToDoTheAudioButIKindaDontCareRightNow = vec;
    }
    public void Roll()
    {
        if (IsRolling) return;
        IsRolling = true;
        state = "rolling";
        rollTimer = rollTime;
        statetimer = 0;

        bgPlane.material.SetFloat("_Intensity", 1);
        moneyText.text = $"Rolling!";

        SoundManager.PlayEffect(LeverSound, ReallyHackyAndBadWayToDoTheAudioButIKindaDontCareRightNow, 0.5f);

        GameManager.Singleton.AddCash(-Cost);
    }

    void ExtraAnims()
    {
        var x = animCurve.Evaluate(state != "rolling" ? 1 - statetimer : statetimer);

        textPos.transform.position = textPos0.position + (textPos1.position - textPos0.position) * x;
        slotsContainer.transform.position = slotPos0.position + (slotPos1.position - slotPos0.position) * x;
    }

    AudioClip GetAudio(Rarity rar)
    {
        return sounds[(int)rar];
    }

    public bool CanRoll()
    {
        return !IsRolling && GameManager.Singleton.GetCash() >= Cost && state == "idle";
    }
    
    public bool IsWaiting()
    {
        return state == "waiting";
    }

    public void TryEquip()
    {
        if(chosenSlot.IsCashInsteadOfTurret)
        {
            GameManager.Singleton.AddCash(chosenSlot.CashPrize);
            state = "idle";
            ResetText();
            return;
        }
        if (chosenSlot.IsGun)
        {
            GameManager.Singleton.Inventory.AddWeapon(Instantiate(chosenSlot.SlotGun, Camera.main.transform).gameObject);
            state = "idle";
            ResetText();
            return;
        }
        if (GameManager.Singleton.Inventory.AddTurret(chosenSlot.SlotTurret))
        {
            chosenSlot.SlotTurret.gameObject.transform.parent = GameManager.Singleton.transform;
            chosenSlot.SlotTurret.IsActiveAndRealAndStuff = true;
            chosenSlot.SlotTurret.gameObject.transform.localScale = Vector3.one;
            chosenSlot.SlotTurret = null;
            state = "idle";
            ResetText();
        }
        else
            moneyText.text = $"Need an empty inventory slot!";
    }

    void ResetText()
    {
        moneyText.text = $"Gamble for {Cost}!";
    }

    public static GambaScene GetGamba(Rarity rar)
    {
        if (rar == Rarity.Uncommon) return Gamba_Uncommon;
        if (rar == Rarity.Rare) return Gamba_Rare;
        if (rar == Rarity.Epic) return Gamba_Epic;
        return Gamba_Legendary;
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}
