using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws the score of the player and the difficulty as two lines. New points come in from the right.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public class DdaLineGraph : MaskableGraphic
{
    public const int MaxPoints = 120;

    [Header("Graph Settings")]
    [SerializeField] private Color gridColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
    [SerializeField] private Color performanceColor = Color.cyan;
    [SerializeField] private Color difficultyColor = Color.yellow;
    [SerializeField] private float lineWidth = 2f;
    [SerializeField] private int gridLinesX = 10;
    [SerializeField] private int gridLinesY = 4;

    private IReadOnlyList<DdaGraphPoint> points = System.Array.Empty<DdaGraphPoint>();

    public void SetPoints(IReadOnlyList<DdaGraphPoint> newPoints)
    {
        points = newPoints;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Vector2 size = rectTransform.rect.size;
        DrawGrid(vh, size);
        for (int i = 1; i < points.Count; i++)
        {
            AddLine(vh, PlaceOf(i - 1, points[i - 1].Score, size), PlaceOf(i, points[i].Score, size), lineWidth, performanceColor);
            AddLine(vh, PlaceOf(i - 1, points[i - 1].Difficulty, size), PlaceOf(i, points[i].Difficulty, size), lineWidth, difficultyColor);
        }
    }

    private void DrawGrid(VertexHelper vh, Vector2 size)
    {
        for (int i = 0; i <= gridLinesY; i++)
        {
            float y = size.y / gridLinesY * i;
            AddLine(vh, new Vector2(0f, y), new Vector2(size.x, y), 1f, gridColor);
        }

        for (int i = 0; i <= gridLinesX; i++)
        {
            float x = size.x / gridLinesX * i;
            AddLine(vh, new Vector2(x, 0f), new Vector2(x, size.y), 1f, gridColor);
        }
    }

    private Vector2 PlaceOf(int index, float value, Vector2 size)
    {
        float x = (MaxPoints - points.Count + index) / (MaxPoints - 1f);
        return new Vector2(x, Mathf.Clamp01(value / 100f)) * size;
    }

    private static void AddLine(VertexHelper vh, Vector2 start, Vector2 end, float width, Color color)
    {
        Vector2 side = Vector2.Perpendicular((end - start).normalized) * (width * 0.5f);
        int first = vh.currentVertCount;
        foreach (Vector2 corner in new[] { start - side, start + side, end + side, end - side })
        {
            vh.AddVert(corner, color, Vector4.zero);
        }

        vh.AddTriangle(first, first + 1, first + 2);
        vh.AddTriangle(first + 2, first + 3, first);
    }
}
