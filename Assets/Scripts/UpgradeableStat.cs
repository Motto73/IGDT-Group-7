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
        return BaseValue + AddPerUpgrade * Upgrades;
    }

    public float GetCurrentPrice()
    {
        return UpgradePrice + Upgrades * PriceIncrease;
    }

    public void Upgrade()
    {
        Upgrades++;
    }
}
