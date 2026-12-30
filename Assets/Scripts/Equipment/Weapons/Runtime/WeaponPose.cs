using UnityEngine;

/// <summary>Where a weapon's picture has to be so that its handle lies in the hand and its tip points in a direction.</summary>
public readonly struct WeaponPose
{
    private WeaponPose(Vector2 position, float rotation, Vector2 scale, Vector2 tip)
    {
        Position = position;
        Rotation = rotation;
        Scale = scale;
        Tip = tip;
    }

    public Vector2 Position { get; }
    public float Rotation { get; }

    /// <summary>World scale. Its height is negative while the picture is mirrored.</summary>
    public Vector2 Scale { get; }

    public Vector2 Tip { get; }

    /// <param name="angle">Direction the tip has to point in, in degrees.</param>
    /// <param name="isMirrored">Turns the picture over, so that a weapon held to the left is not upside down.</param>
    /// <param name="spriteAngle">Direction the tip points in inside the picture.</param>
    /// <param name="grip">Place of the hand along the weapon: 0 is the end of the handle, 1 is the tip.</param>
    public static WeaponPose Of(Bounds sprite, Vector2 hand, float angle, bool isMirrored, float spriteAngle, float grip, float size)
    {
        Vector2 along = DirectionOf(spriteAngle);
        float halfLength = Mathf.Abs(along.x) * sprite.extents.x + Mathf.Abs(along.y) * sprite.extents.y;
        Vector2 handle = (Vector2)sprite.center + along * (halfLength * (2f * grip - 1f));
        Vector2 end = (Vector2)sprite.center + along * halfLength;

        var scale = new Vector2(size, isMirrored ? -size : size);
        float rotation = angle - (isMirrored ? -spriteAngle : spriteAngle);
        Quaternion turn = Quaternion.Euler(0f, 0f, rotation);

        Vector2 position = hand - (Vector2)(turn * (handle * scale));
        Vector2 tip = position + (Vector2)(turn * (end * scale));
        return new WeaponPose(position, rotation, scale, tip);
    }

    public static Vector2 DirectionOf(float angle)
    {
        return new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
    }

    public static float AngleOf(Vector2 direction)
    {
        return Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }
}
