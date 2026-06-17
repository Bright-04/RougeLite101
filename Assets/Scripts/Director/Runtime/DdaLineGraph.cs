using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class DdaLineGraph : MaskableGraphic
{
    [Header("Graph Settings")]
    [SerializeField] private Color gridColor = new Color(0.2f, 0.2f, 0.2f, 0.5f);
    [SerializeField] private Color performanceColor = Color.cyan;
    [SerializeField] private Color difficultyColor = Color.yellow;
    [SerializeField] private float lineWidth = 2f;
    [SerializeField] private int gridLinesX = 10;
    [SerializeField] private int gridLinesY = 4;

    private List<DdaTelemetryService.DdaGraphPoint> points = new List<DdaTelemetryService.DdaGraphPoint>();

    public void SetPoints(List<DdaTelemetryService.DdaGraphPoint> newPoints)
    {
        points = newPoints;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        Rect rect = rectTransform.rect;
        float width = rect.width;
        float height = rect.height;

        // 1. Draw Grid
        DrawGrid(vh, width, height);

        if (points == null || points.Count < 2)
        {
            return;
        }

        // Draw Performance Score (Line A)
        DrawLine(vh, width, height, true);

        // Draw Difficulty Level (Line B)
        DrawLine(vh, width, height, false);
    }

    private void DrawGrid(VertexHelper vh, float width, float height)
    {
        // Horizontal grid lines
        for (int i = 0; i <= gridLinesY; i++)
        {
            float y = (height / gridLinesY) * i;
            AddLineSegment(vh, new Vector2(0, y), new Vector2(width, y), 1f, gridColor);
        }

        // Vertical grid lines
        for (int i = 0; i <= gridLinesX; i++)
        {
            float x = (width / gridLinesX) * i;
            AddLineSegment(vh, new Vector2(x, 0), new Vector2(x, height), 1f, gridColor);
        }
    }

    private void DrawLine(VertexHelper vh, float width, float height, bool isPerformance)
    {
        Color color = isPerformance ? performanceColor : difficultyColor;
        int maxPoints = 120;
        int count = points.Count;

        for (int i = 0; i < count - 1; i++)
        {
            // X coordinate goes from left to right based on position in history
            // We align it to the right so it rolls correctly
            float x1 = (width / (maxPoints - 1)) * (maxPoints - count + i);
            float x2 = (width / (maxPoints - 1)) * (maxPoints - count + i + 1);

            // Y coordinate maps 0-100 to 0-height
            float val1 = isPerformance ? points[i].performanceScore : points[i].difficultyLevel;
            float val2 = isPerformance ? points[i + 1].performanceScore : points[i + 1].difficultyLevel;

            float y1 = (val1 / 100f) * height;
            float y2 = (val2 / 100f) * height;

            // Clamp Y coordinates within the graph bounds
            y1 = Mathf.Clamp(y1, 0f, height);
            y2 = Mathf.Clamp(y2, 0f, height);

            AddLineSegment(vh, new Vector2(x1, y1), new Vector2(x2, y2), lineWidth, color);
        }
    }

    private void AddLineSegment(VertexHelper vh, Vector2 start, Vector2 end, float thickness, Color color)
    {
        Vector2 dir = (end - start).normalized;
        if (dir == Vector2.zero) dir = Vector2.right;
        Vector2 perp = new Vector2(-dir.y, dir.x) * (thickness * 0.5f);

        UIVertex[] vertices = new UIVertex[4];
        Vector2[] positions = new Vector2[4]
        {
            start - perp,
            start + perp,
            end + perp,
            end - perp
        };

        for (int i = 0; i < 4; i++)
        {
            UIVertex vertex = UIVertex.simpleVert;
            vertex.position = positions[i];
            vertex.color = color;
            vertices[i] = vertex;
        }

        vh.AddUIVertexQuad(vertices);
    }
}
