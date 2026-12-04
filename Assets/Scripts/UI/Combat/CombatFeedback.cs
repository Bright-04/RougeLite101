using System.Collections.Generic;
using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>
/// Makes hits felt: numbers, bars above enemies, a very short freeze and a moving camera.
/// HitImpact says how much of it a hit gets.
/// </summary>
public class CombatFeedback : MonoBehaviour
{
    // After a freeze time runs at least this long, unless a harder hit lands.
    private const float FreezeGap = 0.12f;
    private const float CriticalScale = 1.5f;
    private const float NumberSpread = 0.3f;
    private const float PlayerHeadHeight = 1.4f;

    [SerializeField] private DamageNumber numberPrefab;
    [SerializeField] private EnemyHealthBar barPrefab;
    [SerializeField] private Color hitColor = Color.white;
    [SerializeField] private Color criticalColor = Color.yellow;
    [SerializeField] private Color playerHurtColor = Color.red;

    private readonly List<DamageNumber> numbers = new List<DamageNumber>();
    private readonly List<EnemyHealthBar> bars = new List<EnemyHealthBar>();

    private float lastFreeze;
    private float freezeEnd;

    private void OnEnable()
    {
        PlayerDamage.Landed += OnPlayerHit;
        PlayerStats.Hurt += OnPlayerHurt;
    }

    private void OnDisable()
    {
        PlayerDamage.Landed -= OnPlayerHit;
        PlayerStats.Hurt -= OnPlayerHurt;
        GamePause.IsFrozen = false;
    }

    private void Update()
    {
        if (GamePause.IsFrozen && Time.unscaledTime >= freezeEnd)
        {
            GamePause.IsFrozen = false;
        }
    }

    private static Vector3 TopOf(Component target)
    {
        if (target is EnemyHealth enemy)
        {
            return enemy.HeadPosition;
        }

        Vector3 position = target.transform.position;
        if (target is PlayerStats)
        {
            return position + Vector3.up * PlayerHeadHeight;
        }

        SpriteRenderer body = target.GetComponentInChildren<SpriteRenderer>();
        return body != null ? new Vector3(position.x, body.bounds.max.y) : position;
    }

    private void OnPlayerHit(IDamageable target, HitDamage damage)
    {
        if (!(target is Component body))
        {
            return;
        }

        AudioPlayer.Play(damage.IsCritical ? Sound.CriticalHit : Sound.Hit);
        ShowNumber(damage.Amount, damage.IsCritical ? criticalColor : hitColor, damage.IsCritical ? CriticalScale : 1f, body);

        EnemyHealth enemy = target as EnemyHealth;
        if (enemy != null && !enemy.IsDead && !(enemy is BossHealth))
        {
            ShowBar(enemy);
        }

        float share = enemy != null ? (float)damage.Amount / enemy.MaxHealth : 0f;
        HitImpact impact = HitImpact.OnEnemy(share, damage.IsCritical, enemy != null && enemy.IsDead, enemy is BossHealth);
        Strike(impact, body);
    }

    private void OnPlayerHurt(PlayerStats player, float damage)
    {
        AudioPlayer.Play(Sound.PlayerHurt);
        ShowNumber(Mathf.RoundToInt(damage), playerHurtColor, 1f, player);
        Strike(HitImpact.OnPlayer(damage / player.MaxHealth), player);
    }

    private void ShowNumber(int amount, Color color, float scale, Component target)
    {
        // Several hits at once must not cover each other.
        Vector3 position = TopOf(target) + Vector3.right * Random.Range(-NumberSpread, NumberSpread);
        Free(numbers, numberPrefab).Show(amount.ToString(), color, scale, position);
    }

    private void ShowBar(EnemyHealth enemy)
    {
        EnemyHealthBar bar = bars.Find(shown => shown.Enemy == enemy);
        (bar != null ? bar : Free(bars, barPrefab)).Show(enemy);
    }

    private T Free<T>(List<T> pool, T prefab) where T : Component
    {
        T free = pool.Find(item => !item.gameObject.activeSelf);
        if (free == null)
        {
            free = Instantiate(prefab, transform);
            pool.Add(free);
        }

        return free;
    }

    private void Strike(HitImpact impact, Component target)
    {
        BodyPicture picture = BodyPicture.Of(target);
        if (picture != null)
        {
            picture.Squash(impact.Squash);
        }

        CameraFollow.Shake(impact.Shake);
        if (PlayerMovement.Instance != null)
        {
            Vector2 direction = target.transform.position - PlayerMovement.Instance.transform.position;
            CameraFollow.Kick(direction.normalized * impact.Kick);
        }

        Freeze(impact.Freeze);
    }

    private void Freeze(float seconds)
    {
        // Many small hits in a row must not slow the game down.
        float now = Time.unscaledTime;
        if (now < freezeEnd + FreezeGap && seconds <= lastFreeze)
        {
            return;
        }

        lastFreeze = seconds;
        freezeEnd = now + seconds;
        GamePause.IsFrozen = true;
    }
}
