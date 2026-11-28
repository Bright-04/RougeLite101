using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Chooses the next attack of a boss. Each boss brings its own attacks.</summary>
[RequireComponent(typeof(BossHealth))]
[RequireComponent(typeof(Animator))]
public abstract class BossAI : MonoBehaviour, IEnemyBehaviour
{
    /// <summary>An attack and the time until it can be used again.</summary>
    protected sealed class BossAttack
    {
        private readonly Func<IEnumerator> perform;
        private readonly float cooldown;
        private float readyTime;

        public BossAttack(Func<IEnumerator> perform, float cooldown)
        {
            this.perform = perform;
            this.cooldown = cooldown;
        }

        public bool IsReady => Time.time >= readyTime;

        public IEnumerator Perform()
        {
            yield return perform();
            readyTime = Time.time + cooldown;
        }
    }

    [Header("Fight")]
    [Tooltip("Attacks only while the player is this close.")]
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float firstAttackDelay = 2f;
    [SerializeField] private float pauseBetweenAttacks = 1f;

    private Vector2 bodyCenter;

    /// <summary>Seconds of rest after an attack.</summary>
    public virtual float PauseBetweenAttacks => pauseBetweenAttacks;

    protected Animator Animator { get; private set; }
    protected BossHealth Health { get; private set; }
    protected float BodyRadius { get; private set; }
    protected bool IsAttacking { get; private set; }

    /// <summary>The middle of the solid body.</summary>
    protected Vector2 Center => (Vector2)transform.position + bodyCenter;

    protected static bool HasPlayer => PlayerMovement.Instance != null;
    protected static Vector2 PlayerCenter => PlayerMovement.Instance.Body.bounds.center;

    protected virtual void Awake()
    {
        Animator = GetComponent<Animator>();
        Health = GetComponent<BossHealth>();
        (bodyCenter, BodyRadius) = SpawnRules.BodyOf(gameObject);
    }

    private IEnumerator Start()
    {
        BossAttack[] attacks = CreateAttacks();
        yield return new WaitForSeconds(firstAttackDelay);

        while (true)
        {
            BossAttack[] ready = attacks.Where(attack => attack.IsReady).ToArray();
            if (ready.Length == 0 || !HasPlayer || Vector2.Distance(Center, PlayerCenter) > attackRange)
            {
                yield return null;
                continue;
            }

            IsAttacking = true;
            yield return ready[Random.Range(0, ready.Length)].Perform();
            IsAttacking = false;
            yield return new WaitForSeconds(PauseBetweenAttacks);
        }
    }

    protected abstract BossAttack[] CreateAttacks();

    /// <summary>Puts the middle of the body somewhere else at once.</summary>
    protected void PlaceAt(Vector2 center)
    {
        Vector2 position = center - bodyCenter;
        GetComponent<Rigidbody2D>().position = position;
        transform.position = position;
    }
}
