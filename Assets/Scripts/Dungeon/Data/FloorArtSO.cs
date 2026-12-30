using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>The pictures a theme's floors are drawn with. One cell is 16x16 pixels.</summary>
[CreateAssetMenu(menuName = "Dungeon/Floor Art")]
public class FloorArtSO : ScriptableObject
{
    [Serializable]
    public class WallSprites
    {
        public WallPart part;
        [Tooltip("One of these is chosen for every cell.")]
        public Sprite[] sprites;
    }

    [Serializable]
    public class Obstacle
    {
        public Sprite sprite;
        [Tooltip("Cells the obstacle covers.")]
        public Vector2Int size = new Vector2Int(2, 2);
        [Tooltip("Lies below the obstacle. Both pictures have the same centre.")]
        public Sprite shadow;
    }

    [Serializable]
    public struct Lamp
    {
        public Color color;
        [Min(0f)] public float intensity;
        [Tooltip("In units.")]
        [Min(0f)] public float radius;

        public readonly void ApplyTo(Light2D light)
        {
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = radius * 0.1f;
            light.falloffIntensity = 0.6f;
        }
    }

    [Serializable]
    public struct Air
    {
        public Color color;
        [Tooltip("New specks per second in and around the view.")]
        [Min(0f)] public float perSecond;
        [Tooltip("Units per second.")]
        public Vector2 drift;
    }

    [Header("Ground")]
    [SerializeField] private Sprite[] ground;
    [SerializeField] private Sprite[] details;
    [Range(0f, 0.2f)]
    [SerializeField] private float detailChance = 0.03f;

    [Header("Walls")]
    [SerializeField] private WallSprites[] walls;
    [Tooltip("Optional. A second row on top of the back walls.")]
    [SerializeField] private Sprite[] upperWall = Array.Empty<Sprite>();
    [SerializeField] private Sprite door;

    [Header("Obstacles")]
    [SerializeField] private Obstacle[] obstacles;
    [SerializeField] private Obstacle pillar;

    [Header("Outside")]
    [SerializeField] private Color outsideColor = Color.black;
    [Tooltip("Optional. Fills the outside, such as trees.")]
    [SerializeField] private Sprite[] outsideObjects;
    [Tooltip("Optional. Fills the outside and fades away from the rooms.")]
    [SerializeField] private Sprite[] rock = Array.Empty<Sprite>();

    [Header("Light")]
    [Tooltip("Darkens ground and walls, so that characters stand out.")]
    [SerializeField] private Color groundTint = Color.white;
    [SerializeField] private Lamp playerLamp;
    [Tooltip("Optional. Hangs on the back walls.")]
    [SerializeField] private Sprite torch;
    [SerializeField] private Lamp torchLamp;

    [Header("Air")]
    [Tooltip("Tiny specks that float through the view, such as fireflies or embers.")]
    [SerializeField] private Air air;

    public IReadOnlyList<Sprite> Ground => ground;
    public IReadOnlyList<Sprite> Details => details;
    public float DetailChance => detailChance;
    public IReadOnlyList<Sprite> UpperWall => upperWall;
    public Sprite Door => door;
    public Color OutsideColor => outsideColor;
    public IReadOnlyList<Sprite> OutsideObjects => outsideObjects;
    public IReadOnlyList<Sprite> Rock => rock;
    public Color GroundTint => groundTint;
    public Lamp PlayerLamp => playerLamp;
    public Sprite Torch => torch;
    public Lamp TorchLamp => torchLamp;
    public Air FloatingSpecks => air;
    public Vector2Int PillarSize => pillar.size;
    public Vector2Int[] ObstacleSizes => obstacles.Select(obstacle => obstacle.size).ToArray();

    public IReadOnlyList<Sprite> Wall(WallPart part)
    {
        WallSprites wall = walls.FirstOrDefault(candidate => candidate.part == part);
        return wall != null ? wall.sprites : Array.Empty<Sprite>();
    }

    public Sprite ObstacleSprite(int kind) => ObstacleOf(kind).sprite;

    public Sprite ObstacleShadow(int kind) => ObstacleOf(kind).shadow;

    private Obstacle ObstacleOf(int kind) => kind == ObstaclePlan.Pillar ? pillar : obstacles[kind];
}
