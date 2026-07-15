using UnityEngine;

public class ProjectileWeapon : Weapon
{
    [Header("Projectile")]
    [SerializeField] protected GameObject projectilePrefab;
    [SerializeField] protected Transform shootPoint;
    [SerializeField] private GameObject defaultProjectilePrefab;
    [SerializeField] private Transform defaultShootPoint;

    protected float projectileSpeed = 15f;
    protected int weaponDamage = 1;
    protected float projectileRange = 10f;
    protected int projectileCount = 1;
    protected float spreadAngle = 0f;

    private SpriteRenderer spriteRenderer;
    private WeaponController weaponController;
    private Vector2 aimDirection = Vector2.right;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        weaponController = GetComponentInParent<WeaponController>();
        EnsureDefaults();
    }

    private void Update()
    {
        FollowPlayerDirection();
    }

    public override void Initialize(WeaponDefinitionSO definition)
    {
        EnsureDefaults();
        base.Initialize(definition);

        if (definition == null)
        {
            return;
        }

        if (definition.ProjectilePrefab != null)
        {
            projectilePrefab = definition.ProjectilePrefab;
        }

        projectileSpeed = definition.ProjectileSpeed;
        weaponDamage = definition.Damage;
        projectileRange = definition.Range;
        projectileCount = Mathf.Max(1, definition.ProjectileCount);
        spreadAngle = definition.SpreadAngle;

        UpdateAimState();
    }

    public override void Use()
    {
        if (!CanShoot())
        {
            return;
        }

        SpawnProjectiles(spriteRenderer);
    }

    protected bool CanShoot()
    {
        if (Time.time < nextUseTime)
        {
            return false;
        }

        nextUseTime = Time.time + cooldown;
        return true;
    }

    protected void SpawnProjectiles(SpriteRenderer sortingSource = null)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning($"{GetType().Name}: projectilePrefab is null!", this);
            return;
        }

        PlayerStats player = GetComponentInParent<PlayerStats>();
        int count = Mathf.Max(1, projectileCount);
        float angleStep = count > 1 ? spreadAngle / (count - 1) : 0f;
        float startAngle = count > 1 ? -spreadAngle * 0.5f : 0f;

        for (int i = 0; i < count; i++)
        {
            Vector2 direction = Quaternion.Euler(0f, 0f, startAngle + angleStep * i) * aimDirection;
            GameObject projectile = ProjectilePool.Instance.Get(projectilePrefab, GetProjectileSpawnPosition(), Quaternion.identity);
            if (projectile.TryGetComponent(out PlayerProjectile playerProjectile))
            {
                playerProjectile.Launch(direction, PlayerDamage.Weapon(weaponDamage, player), projectileSpeed, projectileRange);
            }

            ApplyProjectileSorting(projectile, sortingSource);
            projectile.SetActive(true);
        }
    }

    private void ApplyProjectileSorting(GameObject projectile, SpriteRenderer sortingSource)
    {
        SpriteRenderer projectileSprite = projectile.GetComponentInChildren<SpriteRenderer>();
        if (projectileSprite == null)
        {
            return;
        }

        if (projectile.transform.localScale.magnitude < 0.5f)
        {
            projectile.transform.localScale = new Vector3(2f, 2f, 1f);
        }

        if (sortingSource != null)
        {
            projectileSprite.sortingLayerID = sortingSource.sortingLayerID;
            projectileSprite.sortingOrder = sortingSource.sortingOrder + 1;
        }
        else
        {
            projectileSprite.sortingOrder = 100;
        }
    }

    private void EnsureDefaults()
    {
        if (projectilePrefab == null)
        {
            projectilePrefab = defaultProjectilePrefab;
        }

        if (shootPoint == null)
        {
            shootPoint = defaultShootPoint;
        }
    }

    private void FollowPlayerDirection()
    {
        UpdateAimState();
    }

    private void UpdateAimState()
    {
        if (PlayerMovement.Instance == null)
        {
            return;
        }

        Vector2 currentAimDirection = PlayerMovement.Instance.LastAimDirection;
        if (currentAimDirection.sqrMagnitude < 0.0001f)
        {
            return;
        }

        aimDirection = currentAimDirection.normalized;
    }

    private Vector3 GetProjectileSpawnPosition()
    {
        if (weaponDefinition != null)
        {
            WeaponRig rig = GetComponentInChildren<WeaponRig>(true);
            WeaponRigRuntimeResolution resolution = WeaponAlignmentUtility.ResolveRuntimeRig(weaponDefinition, rig);

            if (resolution.ResolvedMode == WeaponRigPointSourceMode.UsePresetRig)
            {
                if (weaponController == null)
                {
                    weaponController = GetComponentInParent<WeaponController>();
                }

                if (weaponController != null)
                {
                    return weaponController.GetProjectileSpawnPoint(weaponDefinition, aimDirection);
                }

                return WeaponAlignmentUtility.CalculateWeaponPose(transform.position, aimDirection, weaponDefinition, rig).ProjectileSpawnPoint;
            }

            if (shootPoint != null)
            {
                return new Vector3(shootPoint.position.x, shootPoint.position.y, 0f);
            }

            if (weaponController == null)
            {
                weaponController = GetComponentInParent<WeaponController>();
            }

            if (weaponController != null)
            {
                return weaponController.GetProjectileSpawnPoint(weaponDefinition, aimDirection);
            }

            return WeaponAlignmentUtility.CalculateWeaponPose(transform.position, aimDirection, weaponDefinition, rig).ProjectileSpawnPoint;
        }

        if (shootPoint != null)
        {
            return new Vector3(shootPoint.position.x, shootPoint.position.y, 0f);
        }

        return transform.position;
    }
}
