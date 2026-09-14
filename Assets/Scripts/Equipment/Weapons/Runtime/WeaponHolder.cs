using UnityEngine;

/// <summary>
/// The player's arm. It sits at the shoulders, moves the hand toward the aim and puts the weapon in use into it.
/// </summary>
public class WeaponHolder : MonoBehaviour
{
    private const float ArtPixel = 1f / 16f;
    private const float AimsUpFrom = 0.35f;
    private const int InFrontOfBody = 1;
    private const int BehindBody = -1;

    [Tooltip("How far the hand gets from the shoulders. Less upward and downward, because the player is seen from above.")]
    [SerializeField] private Vector2 reach = new Vector2(0.6f, 0.4f);

    private Weapon weapon;

    public Vector2 Center => transform.position;
    public float Reach => reach.x;
    public Vector2 Aim { get; private set; } = Vector2.right;
    public WeaponPose Pose { get; private set; }

    /// <summary>Shows this weapon in the hand. Null leaves the hand empty.</summary>
    public void Hold(Weapon newWeapon)
    {
        if (weapon != null && weapon != newWeapon)
        {
            weapon.gameObject.SetActive(false);
        }

        weapon = newWeapon;
        if (weapon != null)
        {
            weapon.gameObject.SetActive(true);
            PlaceWeapon();
        }
    }

    private void LateUpdate()
    {
        if (weapon != null)
        {
            PlaceWeapon();
        }
    }

    public void PlaceWeapon()
    {
        Aim = weapon.LockedAim ?? AimOfPlayer();

        // Raising the tip means turning left when aiming right, and turning right when aiming left.
        bool isMirrored = Aim.x < 0f;
        float angle = WeaponPose.AngleOf(Aim) + (isMirrored ? -weapon.Raise : weapon.Raise);

        WeaponDefinitionSO definition = weapon.Definition;
        Vector2 hand = Center + Aim * reach + Aim * (definition.Hold.Stretch + weapon.Push);
        Sprite sprite = definition.ItemImage;
        float size = definition.VisualScale * sprite.pixelsPerUnit * ArtPixel;
        Pose = WeaponPose.Of(sprite.bounds, hand, angle, isMirrored, definition.SpriteAngle, definition.Hold.Grip, size);

        Transform picture = weapon.transform;
        Vector3 parentScale = transform.lossyScale;
        picture.SetPositionAndRotation(Pose.Position, Quaternion.Euler(0f, 0f, Pose.Rotation));
        picture.localScale = new Vector3(Pose.Scale.x / parentScale.x, Pose.Scale.y / parentScale.y, 1f);
        weapon.Picture.sortingOrder = Aim.y > AimsUpFrom ? BehindBody : InFrontOfBody;
    }

    private Vector2 AimOfPlayer()
    {
        return PlayerMovement.Instance != null ? PlayerMovement.Instance.LastAimDirection : Aim;
    }
}
