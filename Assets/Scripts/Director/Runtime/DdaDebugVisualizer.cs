using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Shows what the AI Director does. F1 opens the panel, F2 writes the history to CSV files.</summary>
public class DdaDebugVisualizer : MonoBehaviour
{
    private const int ShownDecisions = 20;
    private const float SampleInterval = 1f;

    [SerializeField] private GameObject visualPanel;
    [SerializeField] private TMP_Text statusBannerText;
    [SerializeField] private TMP_Text metricsText;
    [SerializeField] private TMP_Text modifiersText;
    [SerializeField] private TMP_Text historyText;
    [SerializeField] private DdaLineGraph lineGraph;

    private readonly List<DdaGraphPoint> points = new List<DdaGraphPoint>();
    private float nextSampleTime;

    private void Awake()
    {
        visualPanel.SetActive(false);
    }

    private void Update()
    {
        // Also samples while the panel is closed, so it opens with a history.
        if (Time.time >= nextSampleTime)
        {
            nextSampleTime = Time.time + SampleInterval;
            Sample();
            Refresh();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.f1Key.wasPressedThisFrame)
        {
            visualPanel.SetActive(!visualPanel.activeSelf);
            Refresh();
        }

        if (keyboard.f2Key.wasPressedThisFrame)
        {
            Export();
        }
    }

    private void Sample()
    {
        AIDirector director = AIDirector.Current;
        points.Add(new DdaGraphPoint(Time.time, director.CurrentScore(), HeightOf(director.Profile.Type)));
        if (points.Count > DdaLineGraph.MaxPoints)
        {
            points.RemoveAt(0);
        }
    }

    private void Refresh()
    {
        if (!visualPanel.activeSelf)
        {
            return;
        }

        AIDirector director = AIDirector.Current;
        DdaRuntimeModifiers modifiers = director.Modifiers;

        statusBannerText.text = "<b>AI DIRECTOR</b>\n" +
                                $"Difficulty: <color=yellow>{director.Profile.Type}</color>\n" +
                                $"Reason: <color=#AAAAAA>{director.Profile.Reason}</color>";

        metricsText.text = "<b>ROOM</b>\n" +
                           $"Score: {director.CurrentScore():F1}\n" +
                           $"Active room: {director.Room?.RoomName ?? "None"}";

        modifiersText.text = "<b>MODIFIERS</b>\n" +
                             $"Enemies: {Percent(modifiers.SpawnMultiplier)}\n" +
                             $"Health: {Percent(modifiers.HealthMultiplier)}\n" +
                             $"Damage: {Percent(modifiers.DamageMultiplier)}\n" +
                             $"Speed: {Percent(modifiers.SpeedMultiplier)}";

        historyText.text = $"<b>LAST {ShownDecisions} DECISIONS</b>\n" + string.Join("\n", director.Decisions
            .Reverse()
            .Take(ShownDecisions)
            .Select(decision => $"[{decision.Time:HH:mm:ss}] <color=orange>{decision.Previous} -> {decision.Chosen}</color>\n" +
                                $"  <color=#888888>{decision.Reason}</color>"));

        lineGraph.SetPoints(points);
    }

    private static string Percent(float multiplier)
    {
        return $"{(multiplier - 1f) * 100f:+0;-0;+0}%";
    }

    private static float HeightOf(DdaProfileType type)
    {
        return type switch
        {
            DdaProfileType.Assist => 25f,
            DdaProfileType.Challenge => 75f,
            _ => 50f
        };
    }

    private void Export()
    {
        string folder = Path.Combine(Application.persistentDataPath, "DdaExports");
        string time = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        try
        {
            Directory.CreateDirectory(folder);
            File.WriteAllLines(Path.Combine(folder, $"dda_decisions_{time}.csv"), DdaCsv.Decisions(AIDirector.Current.Decisions));
            File.WriteAllLines(Path.Combine(folder, $"dda_graph_samples_{time}.csv"), DdaCsv.Graph(points));
            Debug.Log($"The difficulty history is in {folder}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Debug.LogError($"The difficulty history could not be written: {exception.Message}");
        }
    }
}
