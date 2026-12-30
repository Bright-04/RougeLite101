using NUnit.Framework;
using UnityEngine;

public class WeaponPoseTests
{
    private static readonly Bounds Picture = new Bounds(new Vector3(0.1f, -0.2f), new Vector3(2f, 2f));
    private static readonly Vector2 Hand = new Vector2(3f, 5f);

    [Test]
    public void Tip_PointsInTheAskedDirection_FromTheHand(
        [Values(-170f, -90f, -30f, 0f, 45f, 90f, 135f, 180f)] float angle,
        [Values(false, true)] bool isMirrored,
        [Values(0f, 45f, 225f)] float spriteAngle)
    {
        WeaponPose pose = WeaponPose.Of(Picture, Hand, angle, isMirrored, spriteAngle, 0.2f, 1.5f);

        Assert.AreEqual(0f, Vector2.Angle(WeaponPose.DirectionOf(angle), pose.Tip - Hand), 0.1f);
    }

    [Test]
    public void Tip_IsFartherFromTheHand_WhenTheGripIsNearTheEnd()
    {
        // The diagonal of the picture is 2.83 units long.
        WeaponPose atTheEnd = WeaponPose.Of(Picture, Hand, 0f, false, 45f, 0f, 1f);
        WeaponPose inTheMiddle = WeaponPose.Of(Picture, Hand, 0f, false, 45f, 0.5f, 1f);

        Assert.AreEqual(2.83f, Vector2.Distance(atTheEnd.Tip, Hand), 0.01f);
        Assert.AreEqual(1.41f, Vector2.Distance(inTheMiddle.Tip, Hand), 0.01f);
    }

    [Test]
    public void MirroredPicture_IsTheOtherWayUp()
    {
        // A point beside the weapon, for example the trigger of a gun, stays below it on both sides.
        Vector2 besideTheAxis = new Vector2(0.5f, -0.5f);

        Assert.Less(HeightOf(besideTheAxis, WeaponPose.Of(Picture, Hand, 0f, false, 45f, 0.5f, 1f)), Hand.y);
        Assert.Less(HeightOf(besideTheAxis, WeaponPose.Of(Picture, Hand, 180f, true, 45f, 0.5f, 1f)), Hand.y);
    }

    private static float HeightOf(Vector2 point, WeaponPose pose)
    {
        Vector2 local = (Vector2)Picture.center + point;
        return pose.Position.y + (Quaternion.Euler(0f, 0f, pose.Rotation) * (local * pose.Scale)).y;
    }
}
