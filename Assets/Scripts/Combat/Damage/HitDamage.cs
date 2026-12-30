/// <summary>How hard one hit is.</summary>
public readonly struct HitDamage
{
    public readonly int Amount;
    public readonly bool IsCritical;

    public HitDamage(int amount, bool isCritical = false)
    {
        Amount = amount;
        IsCritical = isCritical;
    }
}
