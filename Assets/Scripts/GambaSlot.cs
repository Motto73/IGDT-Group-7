using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GambaSlot : MonoBehaviour
{
    //Really should use pooling for these but no time
    [SerializeField] private SpriteRenderer star_pierce;
    [SerializeField] private SpriteRenderer star_range;
    [SerializeField] private SpriteRenderer star_damage;
    [SerializeField] private SpriteRenderer star_firerate;
    public Transform starCenter;

    public Turret SlotTurret;
    public Gun SlotGun;
    public int CashPrize = 0;
    public bool IsCashInsteadOfTurret = false;
    public bool IsGun = false;

    [SerializeField] private Sprite star_unc;
    [SerializeField] private Sprite star_rare;
    [SerializeField] private Sprite star_epic;
    [SerializeField] private Sprite star_leg;
    [SerializeField] private Sprite star_invis;

    [SerializeField] private GameObject particles_unc;
    [SerializeField] private GameObject particles_blue;
    [SerializeField] private GameObject particles_ourple;
    [SerializeField] private GameObject particles_gold;
    [SerializeField] private GameObject tc_coin;
    [SerializeField] private TextMeshPro cashText;

    private GameObject dm;

    public GambaScene.Rarity PrizeRarity;

    public void SetStuff(Turret o)
    {
        if(dm) Destroy(dm);
        cashText.gameObject.SetActive(false);
        tc_coin.gameObject.SetActive(false);
        IsCashInsteadOfTurret = false;
        IsGun = false;

        if (SlotTurret) Destroy(SlotTurret.gameObject);
        SlotTurret = o;
        o.transform.parent = transform;
        o.transform.position = transform.position;

        foreach (var x in o.GetComponentsInChildren<Transform>())
        {
            x.gameObject.layer = gameObject.layer;
        }

        star_pierce.sprite = StarToSprite(o.PierceCount.Stars);
        star_pierce.material.SetFloat("_Boost", StarToBoost(o.PierceCount.Stars));
        star_range.sprite = StarToSprite(o.EngageRange.Stars);
        star_range.material.SetFloat("_Boost", StarToBoost(o.EngageRange.Stars));
        star_damage.sprite = StarToSprite(o.DirectDamage.Stars);
        star_damage.material.SetFloat("_Boost", StarToBoost(o.DirectDamage.Stars));
        star_firerate.sprite = StarToSprite(o.FireRate.Stars);
        star_firerate.material.SetFloat("_Boost", StarToBoost(o.FireRate.Stars));

        var highest = Mathf.Max(o.PierceCount.Stars, o.EngageRange.Stars, o.DirectDamage.Stars, o.FireRate.Stars);

        particles_unc.SetActive(false);
        particles_blue.SetActive(false);
        particles_ourple.SetActive(false);
        particles_gold.SetActive(false);

        if (highest == 4) particles_gold.SetActive(true);
        if (highest == 3) particles_ourple.SetActive(true);
        if (highest == 2) particles_blue.SetActive(true);
        if (highest == 1) particles_unc.SetActive(true);

        PrizeRarity = (GambaScene.Rarity)highest;
    }

    public void SetStuff(Gun g)
    {
        if (dm) Destroy(dm);
        if (SlotTurret) Destroy(SlotTurret.gameObject);

        cashText.gameObject.SetActive(false);
        tc_coin.gameObject.SetActive(false);
        IsCashInsteadOfTurret = false;
        IsGun = true;

        SlotGun = g;

        dm = Instantiate(g.DisplayModel, transform);
        dm.transform.localPosition = Vector3.zero;

        foreach (var x in dm.GetComponentsInChildren<Transform>())
        {
            x.gameObject.layer = gameObject.layer;
        }

        particles_unc.SetActive(g.rarity == GambaScene.Rarity.Uncommon); 
        particles_blue.SetActive(g.rarity == GambaScene.Rarity.Rare);
        particles_ourple.SetActive(g.rarity == GambaScene.Rarity.Epic);
        particles_gold.SetActive(g.rarity == GambaScene.Rarity.Legendary);

        star_pierce.sprite = star_invis;
        star_range.sprite = star_invis;
        star_damage.sprite = star_invis;
        star_firerate.sprite = star_invis;

        PrizeRarity = g.rarity;
    }

    public void SetCash(int cash)
    {
        if (dm) Destroy(dm);
        if (SlotTurret) Destroy(SlotTurret.gameObject);

        IsCashInsteadOfTurret = true;
        IsGun = false;
        cashText.gameObject.SetActive(true);
        tc_coin.SetActive(true);

        float[] chances = { 20, 20, 20, 10, 1 };

        var total = 0f;
        foreach (var chance in chances) total += chance;
        var decider = Random.Range(0, total);

        int stars = 0;
        float sum = 0;
        for (int i = 0; i < chances.Length; i++)
        {
            sum += chances[i];

            if (sum > decider)
            {
                stars = i;
                break;
            }
        }

        particles_unc.SetActive(false);
        particles_blue.SetActive(false);
        particles_ourple.SetActive(false);
        particles_gold.SetActive(false);

        if (stars == 4) particles_gold.SetActive(true);
        if (stars == 3) particles_ourple.SetActive(true);
        if (stars == 2) particles_blue.SetActive(true);
        if (stars == 1) particles_unc.SetActive(true);

        var prize = 0;
        if (stars == 0) prize = 0;
        if (stars == 1) prize = cash / 2;
        if (stars == 2) prize = cash * 2;
        if (stars == 3) prize = cash * 4;
        if (stars == 4) prize = cash * 25;
        CashPrize = prize;

        if(stars != 0)
        cashText.text = prize.ToString();
        else
            cashText.text = "NOTHING";

        star_pierce.sprite = star_invis;
        star_range.sprite = star_invis;
        star_damage.sprite = star_invis;
        star_firerate.sprite = star_invis;


        PrizeRarity = (GambaScene.Rarity)stars;
    }

    float StarToBoost(int star)
    {
        if (star == 4) return 16;
        return star * 3 + 1;
    }

    Sprite StarToSprite(int star)
    {
        if (star == 1) return star_unc;
        if (star == 2) return star_rare;
        if (star == 3) return star_epic;
        if (star == 4) return star_leg;
        return star_invis;
    }
}
