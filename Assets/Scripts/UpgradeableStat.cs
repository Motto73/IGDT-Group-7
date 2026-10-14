using System;

[System.Serializable]
public class UpgradeableStat
{
    public float BaseValue;
    public float AddPerUpgrade;
    public int Upgrades;
    public int MaxUpgrades;

    public UpgradeableStat(float b, float add, int max)
    {
        BaseValue = b;
        AddPerUpgrade = add;
        Upgrades = 0;
        MaxUpgrades = max;
    }

    public bool CanUpgrade()
    {
        return Upgrades < MaxUpgrades;
    }

    public float GetValue()
    {
        return BaseValue + AddPerUpgrade * Upgrades;
    }
}
