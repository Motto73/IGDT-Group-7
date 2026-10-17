using UnityEngine;

/// <summary>
/// Currently unused.
/// </summary>
[CreateAssetMenu(fileName = "Debuff", menuName = "Scriptable Objects/Debuff")]
public class Debuff : ScriptableObject
{
    public string Name = "Debuff";
    public float Duration = 1f;
    public float DamagePerSecond = 0;
    public float SlowPercentage = 0;
    public bool IsLethal = true;
    public StackBehavior StackingBehavior;
    public VisualBehavior VisualEffect;
    
    public enum VisualBehavior
    {
        Bleed,
        Poison,
    }
    public enum StackBehavior
    {
        AccumulateSeparate,
        AccumulateTotal,
        Refresh
    }
}
