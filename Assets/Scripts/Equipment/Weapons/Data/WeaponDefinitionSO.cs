using System.Globalization;
using UnityEngine;
using UnityEngine.Serialization;

public enum WeaponAttackType
{
    None,
    Slash,
    Thrust,
    Projectile,
    MagicProjectile
}

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapons/Weapon Definition")]
public class WeaponDefinitionSO : EquipmentDefinitionSO
{
    // A weapon with this cooldown adds the player's whole power to every hit.
    private const float FullShareCooldown = 0.5f;

    [Header("Look")]
    [SerializeField] private GameObject weaponPrefab;
    [FormerlySerializedAs("alignmentPreset")]
    [SerializeField] private WeaponHoldSO hold;
    [Tooltip("Direction the tip points in inside the picture, in degrees: 0 is right, 90 is up.")]
    [SerializeField] private float spriteAngle = 45f;
    [Tooltip("1 shows one pixel of the picture as one art pixel, which is 1/16 unit.")]
    [SerializeField] private float visualScale = 1f;

    [Header("Attack")]
    [SerializeField] private WeaponAttackType attackType = WeaponAttackType.None;
    [SerializeField] private int damage = 1;
    [SerializeField] private float cooldown = 0.5f;
    [SerializeField] private float knockback = 0f;

    [Header("Swing and thrust")]
    [SerializeField] private float anticipationDuration = 0.05f;
    [SerializeField] private float activeDuration = 0.08f;
    [SerializeField] private float recoveryDuration = 0.12f;
    [SerializeField] private float slashArcDegrees = 90f;
    [SerializeField] private float slashRange = 1f;
    [SerializeField] private float thrustDistance = 1f;
    [SerializeField] private float thrustWidth = 0.35f;

    [Header("Projectile")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private int projectileCount = 1;
    [SerializeField] private float spreadAngle = 0f;
    [Tooltip("How far a projectile flies.")]
    [SerializeField] private float range = 1f;

    /// <summary>The authored text id that saves and registries use.</summary>
    public string WeaponId => EquipmentId;

    public GameObject WeaponPrefab => weaponPrefab;
    public WeaponHoldSO Hold => hold;
    public float SpriteAngle => spriteAngle;
    public float VisualScale => visualScale;

    public WeaponAttackType AttackType => attackType;
    public bool IsMeleeAttack => attackType == WeaponAttackType.Slash || attackType == WeaponAttackType.Thrust;
    public int Damage => damage;
    public float Cooldown => cooldown;
    public float Knockback => knockback;

    public float AnticipationDuration => anticipationDuration;
    public float ActiveDuration => activeDuration;
    public float RecoveryDuration => recoveryDuration;
    public float SlashArcDegrees => slashArcDegrees;
    public float SlashRange => slashRange;
    public float ThrustDistance => thrustDistance;
    public float ThrustWidth => thrustWidth;

    public GameObject ProjectilePrefab => projectilePrefab;
    public float ProjectileSpeed => projectileSpeed;
    public int ProjectileCount => projectileCount;
    public float SpreadAngle => spreadAngle;
    public float Range => range;

    /// <summary>
    /// How much of the player's power one hit adds. Slow weapons add more and shots of one attack split it,
    /// so power is worth the same with every weapon.
    /// </summary>
    public float PowerShare => cooldown / FullShareCooldown / (IsMeleeAttack ? 1 : Mathf.Max(1, projectileCount));

    /// <summary>The stat that makes this weapon stronger.</summary>
    public StatType PowerStat => attackType == WeaponAttackType.MagicProjectile ? StatType.AbilityPower : StatType.AttackDamage;

    protected override string DescribeAbilities()
    {
        string shots = !IsMeleeAttack && projectileCount > 1 ? $" x {projectileCount}" : "";
        string rate = cooldown > 0f ? $"\n{(1f / cooldown).ToString("0.#", CultureInfo.InvariantCulture)} attacks per second" : "";
        string power = PowerStat == StatType.AbilityPower ? "\nUses ability power" : "";
        return $"{damage}{shots} Damage{rate}{power}";
    }

    public override bool PerformAction(GameObject character)
    {
        return character.TryGetComponent(out EquipmentManager equipment) && equipment.EquipWeapon(this);
    }
}
