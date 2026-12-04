using UnityEngine;

/// <summary>How the player holds one kind of weapon, for example all swords.</summary>
[CreateAssetMenu(fileName = "NewWeaponHold", menuName = "Weapons/Weapon Hold")]
public class WeaponHoldSO : ScriptableObject
{
    [Tooltip("Where the hand is: 0 is the end of the handle, 1 is the tip.")]
    [Range(0f, 1f)]
    [SerializeField] private float grip = 0.15f;

    [Tooltip("Degrees the tip is raised above the aim while the weapon is not in use.")]
    [Range(0f, 90f)]
    [SerializeField] private float restAngle;

    [Tooltip("Units the arm is stretched out farther than usual, for example to hold a bow away from the body.")]
    [SerializeField] private float stretch;

    [Tooltip("Heard with every attack.")]
    [SerializeField] private Sound attackSound;

    public float Grip => grip;
    public float RestAngle => restAngle;
    public float Stretch => stretch;
    public Sound AttackSound => attackSound;
}
