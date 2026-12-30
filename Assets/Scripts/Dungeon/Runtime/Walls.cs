using UnityEngine;

/// <summary>Checks for walls, obstacles and closed doors between two points.</summary>
public static class Walls
{
    private const float DistanceToWall = 0.1f;

    private static readonly RaycastHit2D[] Hits = new RaycastHit2D[1];

    public static int Layers => LayerMask.GetMask(FloorPainter.WallLayer, "InvisibleWall");

    private static ContactFilter2D Filter => new ContactFilter2D { useLayerMask = true, layerMask = Layers };

    public static bool Contain(Collider2D collider)
    {
        return !Filter.IsFilteringLayerMask(collider.gameObject);
    }

    public static bool AreBetween(Vector2 from, Vector2 to)
    {
        return Physics2D.Linecast(from, to, Filter, Hits) > 0;
    }

    /// <summary>The end point, or a point just before the first wall on the way.</summary>
    public static Vector2 LastFreePoint(Vector2 from, Vector2 to)
    {
        return AreBetween(from, to) ? Vector2.MoveTowards(Hits[0].point, from, DistanceToWall) : to;
    }
}
