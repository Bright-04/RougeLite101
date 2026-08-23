using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

public class RoomDoorTests
{
    [Test]
    public void OpenDoor_ShowsNothingAndBlocksNothing()
    {
        GameObject parent = new GameObject("Room");
        try
        {
            FloorArtSO art = AssetDatabase.LoadAssetAtPath<FloorArtSO>("Assets/ScriptableObjects/FloorArt/Forest.asset");
            DoorPlan plan = FloorPlanner.Plan(new FloorSettings { Fights = 3 }, 1).Rooms.SelectMany(room => room.Doors).First();

            RoomDoor door = RoomDoor.Create(plan, art.Door, parent.transform);
            SpriteRenderer[] bars = door.GetComponentsInChildren<SpriteRenderer>(true);

            Assert.IsFalse(door.IsClosed);
            Assert.AreEqual(plan.Area.width * plan.Area.height, bars.Length);
            Assert.IsTrue(bars.All(bar => !bar.enabled), "hidden");
            Assert.IsTrue(bars.All(bar => bar.transform.localScale == Vector3.one), "not squashed");
        }
        finally
        {
            Object.DestroyImmediate(parent);
        }
    }
}
