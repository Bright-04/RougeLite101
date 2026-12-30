using UnityEngine;

[CreateAssetMenu(fileName = "NewSpell", menuName = "Spells/Spell")]
public class Spell : ScriptableObject
{
    public string spellName;
    public float manaCost;
    [Tooltip("A hit does this many times the ability power.")]
    public float abilityPowerFactor;
    public float cooldown;
    public Sprite icon;
    public Sound castSound;
    [Tooltip("Needs a component that implements ISpellEffect.")]
    public GameObject spellPrefab;
}
