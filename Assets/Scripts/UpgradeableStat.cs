using System;

[System.Serializable]
public class UpgradeableStat
{
    public float BaseValue;
    public float AddPerUpgrade;
    public int Upgrades;
    public int MaxUpgrades;
    public float UpgradePrice;
    public float PriceIncrease;

    //A higher quality turret has stars on some stats. 1 star = green, 2 = blue, 3 = purple, 5 = yellow. 
    //Total turret quality comes from total star count
    public int Stars = 0;

    public UpgradeableStat(float b, float add, int max, float upgradePrice, float priceIncrease)
    {
        BaseValue = b;
        AddPerUpgrade = add;
        Upgrades = 0;
        MaxUpgrades = max;
        UpgradePrice = upgradePrice;
        PriceIncrease = priceIncrease;
    }

    public bool CanUpgrade()
    {
        return Upgrades < MaxUpgrades;
    }

    public float GetValue()
    {
        return BaseValue + AddPerUpgrade * GetTotalUpgrades();
    }

    public float GetSellValue()
    {
        float value = 0;
        for (int i = 0; i < Upgrades + Stars; i++)
            value += UpgradePrice + PriceIncrease * i;
        return value * 0.5f;
    }

    public float GetCurrentPrice()
    {
        return UpgradePrice + GetTotalUpgrades() * PriceIncrease;
    }

    public int GetTotalUpgrades()
    {
        return Upgrades + Stars;
    }

    public void Upgrade()
    {
        Upgrades++;
    }
}
