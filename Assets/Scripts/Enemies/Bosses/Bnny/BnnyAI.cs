using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>Stays in one place and leaves it only to attack.</summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BnnyAI : BossAI
{
    private static readonly int SlashParameter = Animator.StringToHash("Skill1_Slash");
    private static readonly int FireParameter = Animator.StringToHash("Skill2_Cast");
    private static readonly int ChargeParameter = Animator.StringToHash("Skill3_Charge");
    private static readonly int ReleaseParameter = Animator.StringToHash("Skill3_Release");

    [Tooltip("Replaces the pause between attacks when less than half of the health is left.")]
    [SerializeField] private float pauseBelowHalfHealth = 1f;

    [Tooltip("Height of the hands above the feet. Fire and the big slash start there.")]
    [SerializeField] private float handHeight = 3.2f;

    [Header("Slash from behind")]
    [SerializeField] private float behindDistance = 1.5f;
    [Tooltip("Time between appearing and the hit. In this time the player can escape.")]
    [FormerlySerializedAs("skill1WindupTime")]
    [SerializeField] private float slashWindUp = 0.7f;
    [FormerlySerializedAs("skill1SlashDuration")]
    [SerializeField] private float slashRecovery = 0.3f;
    [SerializeField] private float slashRadius = 2.5f;
    [SerializeField] private float slashDamage = 20f;
    [SerializeField] private float slashKnockback = 10f;
    [FormerlySerializedAs("skill1Cooldown")]
    [SerializeField] private float slashCooldown = 3f;

    [Header("Circle of fire")]
    [FormerlySerializedAs("fireballProjectilePrefab")]
    [SerializeField] private EnemyProjectile fireballPrefab;
    [SerializeField] private int fireballCount = 12;
    [SerializeField] private float fireballDelay = 0.05f;
    [FormerlySerializedAs("skill2Cooldown")]
    [SerializeField] private float fireCooldown = 4f;

    [Header("Big slash from above")]
    [Tooltip("Distance to the player. Further away, the player could not see the attack coming.")]
    [SerializeField] private float bigSlashDistance = 1.3f;
    [FormerlySerializedAs("bigSlashProjectilePrefab")]
    [SerializeField] private EnemyProjectile bigSlashPrefab;
    [FormerlySerializedAs("skill3ChargeTime")]
    [SerializeField] private float bigSlashCharge = 1.5f;
    [FormerlySerializedAs("skill3ReleaseDuration")]
    [SerializeField] private float bigSlashRecovery = 0.7f;
    [FormerlySerializedAs("skill3Cooldown")]
    [SerializeField] private float bigSlashCooldown = 6f;

    private SpriteRenderer picture;
    private Vector2 home;

    public override float PauseBetweenAttacks => Health.IsBelowHalf ? pauseBelowHalfHealth : base.PauseBetweenAttacks;

    private Vector2 Hands => Center + Vector2.up * handHeight;

    protected override void Awake()
    {
        base.Awake();
        picture = BodyPicture.Of(this).Renderer;
        home = Center;
    }

    private void Update()
    {
        if (!IsAttacking)
        {
            FacePlayer();
        }
    }

    protected override BossAttack[] CreateAttacks()
    {
        return new[]
        {
            new BossAttack(SlashFromBehind, slashCooldown),
            new BossAttack(CastFireCircle, fireCooldown),
            new BossAttack(SlashFromAbove, bigSlashCooldown)
        };
    }

    private IEnumerator SlashFromBehind()
    {
        Vector2 away = (PlayerCenter - Center).normalized;
        PlaceAt(FloorNavigation.NearestFreePlace(PlayerCenter + away * behindDistance, BodyRadius));
        FacePlayer();
        Animator.SetTrigger(SlashParameter);
        yield return new WaitForSeconds(slashWindUp);

        AudioPlayer.Play(Sound.BossSlash);
        if (HasPlayer && Vector2.Distance(Center, PlayerCenter) <= slashRadius)
        {
            EnemyDamage.Hit(PlayerMovement.Instance.gameObject, slashDamage, true, transform, slashKnockback);
        }

        yield return new WaitForSeconds(slashRecovery);
        PlaceAt(home);
    }

    private IEnumerator CastFireCircle()
    {
        Animator.SetTrigger(FireParameter);
        for (int i = 0; i < fireballCount; i++)
        {
            Vector2 direction = Quaternion.Euler(0f, 0f, i * 360f / fireballCount) * Vector2.right;
            Instantiate(fireballPrefab, Hands, Quaternion.identity).Launch(direction);
            yield return new WaitForSeconds(fireballDelay);
        }
    }

    private IEnumerator SlashFromAbove()
    {
        PlaceAt(FloorNavigation.NearestFreePlace(PlayerCenter + Vector2.up * bigSlashDistance, BodyRadius));
        Animator.SetTrigger(ChargeParameter);
        yield return new WaitForSeconds(bigSlashCharge);

        Animator.SetTrigger(ReleaseParameter);
        Instantiate(bigSlashPrefab, Hands, Quaternion.identity).Launch(Vector2.down);
        yield return new WaitForSeconds(bigSlashRecovery);
        PlaceAt(home);
    }

    // The sprites look to the left.
    private void FacePlayer()
    {
        if (HasPlayer)
        {
            picture.flipX = PlayerCenter.x > Center.x;
        }
    }
}
