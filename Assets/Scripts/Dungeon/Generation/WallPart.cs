using UnityEngine;

/// <summary>
/// The piece of wall a cell needs. Sides and corners are named after their place around a room.
/// Blocks are the corners of a wall that stands out into the room, named after their place on the wall.
/// </summary>
public enum WallPart
{
    Top,
    Bottom,
    Left,
    Right,
    CornerTopLeft,
    CornerTopRight,
    CornerBottomLeft,
    CornerBottomRight,
    BlockTopLeft,
    BlockTopRight,
    BlockBottomLeft,
    BlockBottomRight
}

public static class WallParts
{
    public static WallPart At(FloorGrid grid, Vector2Int cell)
    {
        bool above = grid.IsInside(cell + Vector2Int.up);
        bool below = grid.IsInside(cell + Vector2Int.down);
        bool left = grid.IsInside(cell + Vector2Int.left);
        bool right = grid.IsInside(cell + Vector2Int.right);

        if (below)
        {
            return left ? WallPart.BlockBottomLeft : right ? WallPart.BlockBottomRight : WallPart.Top;
        }

        if (above)
        {
            return left ? WallPart.BlockTopLeft : right ? WallPart.BlockTopRight : WallPart.Bottom;
        }

        if (left || right)
        {
            return right ? WallPart.Left : WallPart.Right;
        }

        if (grid.IsInside(cell + new Vector2Int(1, -1)))
        {
            return WallPart.CornerTopLeft;
        }

        if (grid.IsInside(cell + new Vector2Int(-1, -1)))
        {
            return WallPart.CornerTopRight;
        }

        return grid.IsInside(cell + Vector2Int.one) ? WallPart.CornerBottomLeft : WallPart.CornerBottomRight;
    }
}
