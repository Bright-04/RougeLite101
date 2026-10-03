using System.Collections;
using System.Collections.Generic;
using RougeLite.Combat.Damage;
using UnityEngine;

/// <summary>
/// Makes hits felt: numbers, bars above enemies, a very short freeze and a camera shake.
/// Normal hits stay calm. Only critical hits, kills and hits on the player shake the screen.
/// </summary>
public class CombatFeedback : MonoBehaviour
{
    private const float FreezeTime = 0.05f;
    private const float StrongHitShake = 0.08f;
    private const float PlayerHurtShake = 0.16f;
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

    private Coroutine freeze;

    private void OnEnable()
    {
        PlayerDamage.Landed += OnPlayerHit;
        PlayerStats.Hurt += OnPlayerHurt;
    }

    private void OnDisable()
    {
        PlayerDamage.Landed -= OnPlayerHit;
        PlayerStats.Hurt -= OnPlayerHurt;
        EndFreeze();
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

        ShowNumber(damage.Amount, damage.IsCritical ? criticalColor : hitColor, damage.IsCritical ? CriticalScale : 1f, body);

        EnemyHealth enemy = target as EnemyHealth;
        if (enemy != null && !enemy.IsDead && !(enemy is BossHealth))
        {
            ShowBar(enemy);
        }

        if (damage.IsCritical || (enemy != null && enemy.IsDead))
        {
            Strike(StrongHitShake);
        }
    }

    private void OnPlayerHurt(PlayerStats player, float damage)
    {
        ShowNumber(Mathf.RoundToInt(damage), playerHurtColor, 1f, player);
        Strike(PlayerHurtShake);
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

    private void Strike(float shake)
    {
        CameraFollow.Shake(shake);

        // Hits during a freeze do not make it longer, so many hits cannot slow the game down.
        if (freeze == null)
        {
            freeze = StartCoroutine(Freeze());
        }
    }

    private IEnumerator Freeze()
    {
        GamePause.IsFrozen = true;
        yield return new WaitForSecondsRealtime(FreezeTime);
        EndFreeze();
    }

    private void EndFreeze()
    {
        freeze = null;
        GamePause.IsFrozen = false;
    }
}
