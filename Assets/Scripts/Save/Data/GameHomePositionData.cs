using System;
using UnityEngine;

/// <summary>Where the player stood in the hub.</summary>
[Serializable]
public class GameHomePositionData
{
    public float[] position;

    public GameHomePositionData(Vector3 position)
    {
        this.position = new[] { position.x, position.y, position.z };
    }

    public Vector3 ToVector()
    {
        return new Vector3(position[0], position[1], position[2]);
    }
}
