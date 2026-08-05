using UnityEngine;

public static class RectIntExtensions
{
    /// <summary>The same rectangle with more cells on every side.</summary>
    public static RectInt Grown(this RectInt rect, int cells)
    {
        return new RectInt(rect.x - cells, rect.y - cells, rect.width + 2 * cells, rect.height + 2 * cells);
    }
}
