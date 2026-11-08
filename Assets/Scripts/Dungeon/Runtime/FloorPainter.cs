using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

/// <summary>Draws a floor and gives its walls and obstacles colliders. The colliders come from the drawn tiles.</summary>
public class FloorPainter : MonoBehaviour
{
    public const string WallLayer = "Wall";

    private const int OutsideOrder = -20;
    private const int GroundOrder = -19;
    private const int DetailOrder = -18;
    private const int WallOrder = -17;
    private const int ShadowOrder = -17;
    private const int TorchOrder = -16;
    private const int ObstacleOrder = -16;
    private const int FrontWallOrder = 50;

    // The camera shows 18 units to each side and 10 up and down.
    private static readonly Vector2Int OutsideMargin = new Vector2Int(20, 13);
    private static readonly RectInt OutsideObjectCells = new RectInt(-2, 0, 5, 3);
    private static readonly Vector2 ObstacleGap = new Vector2(0.2f, 0.2f);

    private readonly Dictionary<Sprite, Tile> tiles = new Dictionary<Sprite, Tile>();

    private Tilemap outside;
    private Tilemap ground;
    private Tilemap details;
    private Tilemap walls;
    private Tilemap frontWalls;
    private CompositeCollider2D wallCollider;
    private Transform objects;

    private Tilemap[] AllMaps => new[] { outside, ground, details, walls, frontWalls };

    public Collider2D WallCollider => wallCollider;

    public void Paint(FloorPlan plan, FloorGrid grid, FloorArtSO art)
    {
        CreateTilemaps();
        Clear();
        foreach (Tilemap map in AllMaps)
        {
            map.color = art.GroundTint;
        }

        System.Random random = new System.Random(plan.Seed);
        PaintCells(grid, art, random);
        PaintOutside(grid, art, random);
        PaintRock(grid, art, random);
        PlaceObstacles(plan, art);
        HangTorches(grid, art);
        UpdateWallCollider();

        if (Camera.main != null)
        {
            Camera.main.backgroundColor = art.OutsideColor;
        }
    }

    public void Clear()
    {
        if (outside == null)
        {
            return;
        }

        foreach (Tilemap map in AllMaps)
        {
            map.ClearAllTiles();
        }

        for (int i = objects.childCount - 1; i >= 0; i--)
        {
            GameObject child = objects.GetChild(i).gameObject;
            child.SetActive(false);
            if (Application.isPlaying)
            {
                Destroy(child);
            }
            else
            {
                DestroyImmediate(child);
            }
        }
    }

    private void PaintCells(FloorGrid grid, FloorArtSO art, System.Random random)
    {
        foreach (Vector2Int cell in grid.Bounds.allPositionsWithin)
        {
            Vector3Int position = (Vector3Int)cell;
            if (grid.IsInside(cell))
            {
                ground.SetTile(position, TileFor(Choose(art.Ground, random)));
                if (art.Details.Count > 0 && grid.IsWalkable(cell) && random.NextDouble() < art.DetailChance)
                {
                    details.SetTile(position, TileFor(Choose(art.Details, random)));
                }
            }
            else if (grid[cell] == CellKind.Wall)
            {
                WallPart part = WallParts.At(grid, cell);
                Tilemap map = IsInFront(part) ? frontWalls : walls;
                IReadOnlyList<Sprite> upper = UpperWallAt(grid, cell, art);
                map.SetTile(position, TileFor(Choose(upper.Count > 0 ? upper : art.Wall(part), random)));
            }
        }
    }

    private void UpdateWallCollider()
    {
        foreach (Tilemap map in new[] { walls, frontWalls })
        {
            map.GetComponent<TilemapCollider2D>().ProcessTilemapChanges();
        }

        wallCollider.GenerateGeometry();
    }

    // Walls below a room hide the feet of characters who stand at them.
    private static bool IsInFront(WallPart part)
    {
        switch (part)
        {
            case WallPart.Bottom:
            case WallPart.CornerBottomLeft:
            case WallPart.CornerBottomRight:
            case WallPart.BlockTopLeft:
            case WallPart.BlockTopRight:
                return true;
            default:
                return false;
        }
    }

    private void PaintOutside(FloorGrid grid, FloorArtSO art, System.Random random)
    {
        if (art.OutsideObjects.Count == 0)
        {
            return;
        }

        RectInt bounds = grid.Bounds;
        List<Vector3Int> positions = new List<Vector3Int>();
        List<TileBase> chosen = new List<TileBase>();
        for (int y = bounds.yMin - OutsideMargin.y; y < bounds.yMax + OutsideMargin.y; y++)
        {
            // Every second row is moved by half an object, so no gaps show.
            for (int x = bounds.xMin - OutsideMargin.x + (y & 1); x < bounds.xMax + OutsideMargin.x; x += 2)
            {
                if (IsOutside(grid, new RectInt(OutsideObjectCells.x + x, y, OutsideObjectCells.width, OutsideObjectCells.height)))
                {
                    positions.Add(new Vector3Int(x, y, 0));
                    chosen.Add(TileFor(Choose(art.OutsideObjects, random)));
                }
            }
        }

        outside.SetTiles(positions.ToArray(), chosen.ToArray());
    }

    // Lies on the ground tilemap, because it needs no colliders. Nobody gets there.
    private void PaintRock(FloorGrid grid, FloorArtSO art, System.Random random)
    {
        if (art.Rock.Count == 0)
        {
            return;
        }

        RectInt area = new RectInt(grid.Bounds.position - OutsideMargin, grid.Bounds.size + 2 * OutsideMargin);
        float[,] strengths = RockFade.Strengths(grid, area);
        List<TileChangeData> changes = new List<TileChangeData>();
        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            if (grid[cell] != CellKind.Outside)
            {
                continue;
            }

            IReadOnlyList<Sprite> upper = UpperWallAt(grid, cell, art);
            Vector2Int index = cell - area.position;
            Color color = new Color(1f, 1f, 1f, strengths[index.x, index.y]);
            Tile tile = TileFor(Choose(upper.Count > 0 ? upper : art.Rock, random));
            changes.Add(new TileChangeData((Vector3Int)cell, tile, color, Matrix4x4.identity));
        }

        ground.SetTiles(changes.ToArray(), true);
    }

    /// <summary>The second row of a back wall, if the cell is right above one.</summary>
    private static IReadOnlyList<Sprite> UpperWallAt(FloorGrid grid, Vector2Int cell, FloorArtSO art)
    {
        Vector2Int below = cell + Vector2Int.down;
        if (art.UpperWall.Count == 0 || grid.IsInside(cell) || grid[below] != CellKind.Wall)
        {
            return Array.Empty<Sprite>();
        }

        WallPart part = WallParts.At(grid, below);
        switch (part)
        {
            case WallPart.Top:
            case WallPart.BlockBottomLeft:
            case WallPart.BlockBottomRight:
                return art.UpperWall;
            case WallPart.CornerTopLeft:
            case WallPart.CornerTopRight:
                return grid[cell] == CellKind.Outside ? art.Wall(part) : Array.Empty<Sprite>();
            default:
                return Array.Empty<Sprite>();
        }
    }

    private static bool IsOutside(FloorGrid grid, RectInt area)
    {
        foreach (Vector2Int cell in area.allPositionsWithin)
        {
            if (grid[cell] != CellKind.Outside)
            {
                return false;
            }
        }

        return true;
    }

    private void PlaceObstacles(FloorPlan plan, FloorArtSO art)
    {
        foreach (RoomPlan room in plan.Rooms)
        {
            foreach (ObstaclePlan obstacle in room.Obstacles)
            {
                GameObject instance = new GameObject("Obstacle", typeof(SpriteRenderer), typeof(BoxCollider2D));
                instance.layer = LayerMask.NameToLayer(WallLayer);
                instance.transform.SetParent(objects, false);
                instance.transform.position = obstacle.Area.center;
                instance.GetComponent<BoxCollider2D>().size = obstacle.Area.size - ObstacleGap;

                SpriteRenderer spriteRenderer = instance.GetComponent<SpriteRenderer>();
                spriteRenderer.sprite = art.ObstacleSprite(obstacle.Kind);
                spriteRenderer.sortingOrder = ObstacleOrder;

                SpriteRenderer shadow = new GameObject("Shadow").AddComponent<SpriteRenderer>();
                shadow.transform.SetParent(instance.transform, false);
                shadow.sprite = art.ObstacleShadow(obstacle.Kind);
                shadow.sortingOrder = ShadowOrder;
            }
        }
    }

    private void HangTorches(FloorGrid grid, FloorArtSO art)
    {
        if (art.Torch == null)
        {
            return;
        }

        foreach (Vector2Int cell in TorchSpots.Find(grid))
        {
            GameObject torch = new GameObject("Torch", typeof(SpriteRenderer), typeof(Light2D), typeof(Flicker));
            torch.transform.SetParent(objects, false);
            torch.transform.position = FloorGrid.CenterOf(cell);

            SpriteRenderer spriteRenderer = torch.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = art.Torch;
            spriteRenderer.sortingOrder = TorchOrder;

            Light2D shine = torch.GetComponent<Light2D>();
            shine.lightType = Light2D.LightType.Point;
            art.TorchLamp.ApplyTo(shine);
        }
    }

    private void CreateTilemaps()
    {
        if (outside != null)
        {
            return;
        }

        if (GetComponent<Grid>() == null)
        {
            gameObject.AddComponent<Grid>();
        }

        outside = CreateTilemap("Outside", transform, OutsideOrder);
        outside.tileAnchor = new Vector3(0.5f, 0f);
        TilemapRenderer outsideRenderer = outside.GetComponent<TilemapRenderer>();
        outsideRenderer.sortOrder = TilemapRenderer.SortOrder.TopLeft;
        // Outside objects overlap, and only this mode draws all of them from back to front.
        outsideRenderer.mode = TilemapRenderer.Mode.Individual;
        ground = CreateTilemap("Ground", transform, GroundOrder);
        details = CreateTilemap("Details", transform, DetailOrder);

        GameObject wallRoot = new GameObject("Walls", typeof(Rigidbody2D), typeof(CompositeCollider2D));
        wallRoot.layer = LayerMask.NameToLayer(WallLayer);
        wallRoot.transform.SetParent(transform, false);
        wallRoot.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        wallCollider = wallRoot.GetComponent<CompositeCollider2D>();
        wallCollider.geometryType = CompositeCollider2D.GeometryType.Polygons;
        wallCollider.generationType = CompositeCollider2D.GenerationType.Manual;
        walls = CreateWallTilemap("Back Walls", wallRoot.transform, WallOrder);
        frontWalls = CreateWallTilemap("Front Walls", wallRoot.transform, FrontWallOrder);

        objects = new GameObject("Objects").transform;
        objects.SetParent(transform, false);
    }

    private static Tilemap CreateWallTilemap(string mapName, Transform parent, int order)
    {
        Tilemap map = CreateTilemap(mapName, parent, order);
        map.gameObject.layer = LayerMask.NameToLayer(WallLayer);
        map.gameObject.AddComponent<TilemapCollider2D>().compositeOperation = Collider2D.CompositeOperation.Merge;
        return map;
    }

    private static Tilemap CreateTilemap(string mapName, Transform parent, int order)
    {
        GameObject map = new GameObject(mapName, typeof(Tilemap), typeof(TilemapRenderer));
        map.transform.SetParent(parent, false);
        map.GetComponent<TilemapRenderer>().sortingOrder = order;
        return map.GetComponent<Tilemap>();
    }

    private Tile TileFor(Sprite sprite)
    {
        if (!tiles.TryGetValue(sprite, out Tile tile))
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.colliderType = Tile.ColliderType.Grid;
            tiles.Add(sprite, tile);
        }

        return tile;
    }

    private static Sprite Choose(IReadOnlyList<Sprite> sprites, System.Random random)
    {
        return sprites[random.Next(sprites.Count)];
    }

    private void OnDestroy()
    {
        foreach (Tile tile in tiles.Values)
        {
            if (Application.isPlaying)
            {
                Destroy(tile);
            }
            else
            {
                DestroyImmediate(tile);
            }
        }
    }
}
