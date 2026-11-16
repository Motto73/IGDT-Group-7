using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GambaScene : MonoBehaviour
{
    [SerializeField] private Rarity rarity;
    [SerializeField] private Camera cam;
    [SerializeField] private TextMeshPro moneyText;
    [SerializeField] private List<GameObject> dummies = new List<GameObject>();
    [SerializeField] private int NumSlots = 8;
    [SerializeField] private List<GambaSlot> slots = new List<GambaSlot>();
    [SerializeField] private GambaSlot slotTemplate;
    [SerializeField] private Transform slotsContainer;

    [SerializeField] private Sprite star_unc;
    [SerializeField] private Sprite star_rare;
    [SerializeField] private Sprite star_epic;
    [SerializeField] private Sprite star_leg;

    [SerializeField] private float dummyDist = 2f;
    [SerializeField] private float dummySpeed = 2f;
    [SerializeField] private float dummyRotate = 5f;
    [SerializeField] private float rollTime = 5;
    public float rollTimer;

    private static GambaScene Gamba_Uncommon;
    private static GambaScene Gamba_Rare;
    private static GambaScene Gamba_Epic;
    private static GambaScene Gamba_Legendary;

    //Keep turret in machine until pulled out
    private Turret result;

    public bool IsRolling {  get; private set; }
    public int Cost = 600;

    private void Awake()
    {
        if (rarity == Rarity.Uncommon) Gamba_Uncommon = this;
        if (rarity == Rarity.Rare) Gamba_Rare = this;
        if (rarity == Rarity.Epic) Gamba_Epic = this;
        if (rarity == Rarity.Legendary) Gamba_Legendary = this;

        moneyText.text = rarity + " gamba " + Cost;

        var idk = NumSlots * 0.5f * dummyDist;
        for(int i = 0; i < NumSlots;  i++)
        {
            var s = Instantiate(slotTemplate, slotsContainer);
            s.transform.position = slotsContainer.position + new Vector3(-idk + i * dummyDist, 0, 0);
            AddRandomStuff(s);

            slots.Add(s);
        }
    }

    public void Update()
    {
        var mod = 1f;
        if (IsRolling)
        {
            rollTimer -= Time.deltaTime;
            if(rollTimer <= 0)
            {
                IsRolling = false;
                rollTimer = 0;
            }
            mod = Mathf.Pow(Mathf.InverseLerp(0, rollTime, rollTimer), 2) * 50;
        }
        var num = slots.Count;
        var idk = num * 0.5f * dummyDist;
        var spot = slotsContainer.position;

        var speed = -Time.deltaTime * dummySpeed * mod;

        for (int i = 0; i < num; i++)
        {
            slots[i].transform.position += new Vector3(speed, 0, 0);
            if (slots[i].transform.position.x < spot.x - idk)
            {
                slots[i].transform.position += new Vector3(idk * 2, 0, 0);
                AddRandomStuff(slots[i]);
            }
            slots[i].transform.Rotate(new Vector3(0, Time.deltaTime * dummyRotate, 0));
            var size = Mathf.Lerp(1f, 0.75f, Mathf.Pow(Vector3.Distance(slots[i].transform.position, spot) * 0.5f, 2));
            slots[i].transform.localScale = new Vector3(size, size, size);
        }
    }

    void AddRandomStuff(GambaSlot slot)
    {
        var d = dummies[Random.Range(0, dummies.Count)];
        var s = star_unc;
        if (Random.Range(0, 101) > 80) s = star_rare;
        if (Random.Range(0, 101) > 95) s = star_epic;
        if (Random.Range(0, 101) > 99) s = star_leg;
        slot.SetStuff(Instantiate(d), s);
    }

    public void Roll()
    {
        if (IsRolling) return;
        IsRolling = true;
        rollTimer = rollTime;

        GameManager.Singleton.AddCash(-Cost);
    }

    public bool CanRoll()
    {
        return !IsRolling && GameManager.Singleton.GetCash() >= Cost;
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
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}
