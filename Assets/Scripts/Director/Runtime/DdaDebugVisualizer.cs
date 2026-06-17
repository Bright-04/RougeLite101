using System;
using System.IO;
using System.Text;
using UnityEngine;
using TMPro;

public class DdaDebugVisualizer : MonoBehaviour
{
    [Header("UI Panel Reference")]
    [SerializeField] private GameObject visualPanel;

    [Header("TextMeshPro References")]
    [SerializeField] private TMP_Text statusBannerText;
    [SerializeField] private TMP_Text metricsText;
    [SerializeField] private TMP_Text modifiersText;
    [SerializeField] private TMP_Text historyText;

    [Header("Graph Reference")]
    [SerializeField] private DdaLineGraph lineGraph;

    private float updateInterval = 0.5f;
    private float nextUpdateTime;

    private void Start()
    {
        if (visualPanel != null)
        {
            visualPanel.SetActive(false); // Default hidden
            
            // Auto-bind fields if they were lost in the prefab
            TMP_Text[] texts = visualPanel.GetComponentsInChildren<TMP_Text>(true);
            foreach (var txt in texts)
            {
                if (statusBannerText == null && txt.gameObject.name.Contains("Status")) statusBannerText = txt;
                if (metricsText == null && txt.gameObject.name.Contains("Metrics")) metricsText = txt;
                if (modifiersText == null && txt.gameObject.name.Contains("Modifiers")) modifiersText = txt;
                if (historyText == null && txt.gameObject.name.Contains("History")) historyText = txt;
            }
        }
    }

    private void Update()
    {
        var keyboard = UnityEngine.InputSystem.Keyboard.current;

        // Toggle panel visibility
        if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
        {
            if (visualPanel != null)
            {
                visualPanel.SetActive(!visualPanel.activeSelf);
                if (visualPanel.activeSelf)
                {
                    UpdateUI();
                }
            }
        }

        // CSV Export hotkey
        if (keyboard != null && keyboard.f2Key.wasPressedThisFrame)
        {
            ExportTelemetryToCsv();
        }

        // Periodic update while active
        if (visualPanel != null && visualPanel.activeSelf && Time.time >= nextUpdateTime)
        {
            nextUpdateTime = Time.time + updateInterval;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (DdaTelemetryService.Instance == null) return;

        UpdateStatusBanner();
        UpdateMetrics();
        UpdateModifiers();
        UpdateHistory();
        UpdateGraph();
    }

    private void UpdateStatusBanner()
    {
        if (statusBannerText == null) return;

        string stateName = "BALANCED";
        string lastReason = "No adjustments made yet.";

        if (AIDirector.Instance != null)
        {
            stateName = AIDirector.Instance.CurrentProfileType.ToString().ToUpper();
            lastReason = AIDirector.Instance.LastDecisionReason;
        }

        statusBannerText.text = $"<b>AI DIRECTOR STATUS</b>\n" +
                                $"Current State: <color=yellow>{stateName}</color>\n" +
                                $"Last Decision Reason: <color=#AAAAAA>{lastReason}</color>";
    }

    private void UpdateMetrics()
    {
        if (metricsText == null) return;

        float performance = DdaTelemetryService.Instance.GetRealtimeScore();
        float intensity = 0f;
        string intensityBand = "Low";
        string activeRoomName = "None";

        var activeRoom = DdaTelemetryService.Instance.ActiveRoom;
        if (activeRoom != null)
        {
            activeRoomName = activeRoom.roomName;
        }

        if (AIDirector.Instance != null)
        {
            intensity = AIDirector.Instance.CurrentIntensity;
            intensityBand = AIDirector.Instance.CurrentBand.ToString();
        }

        string colorHex = "#00FFFF"; // cyan
        if (performance >= 85f) colorHex = "#FF0000"; // Red (Challenge)
        else if (performance >= 50f) colorHex = "#00FF00"; // Green (Normal)
        else if (performance >= 25f) colorHex = "#FFFF00"; // Yellow (Easy)
        else colorHex = "#0088FF"; // Blue (Recovery)

        metricsText.text = $"<b>DDA METRICS OVERLAY</b>\n" +
                           $"Performance Score: <color={colorHex}>{performance:F1}</color>\n" +
                           $"Director Intensity: {intensity:F1} ({intensityBand})\n" +
                           $"Active Room: {activeRoomName}";
    }

    private void UpdateModifiers()
    {
        if (modifiersText == null) return;

        var mods = DdaTelemetryService.Instance.currentModifiers;
        if (mods == null) return;

        // Display as percentages relative to normal (1.0 = +0%)
        string FormatMod(float val)
        {
            float pct = (val - 1f) * 100f;
            string sign = pct >= 0f ? "+" : "";
            return $"{sign}{pct:F0}% (x{val:F2})";
        }

        modifiersText.text = $"<b>ACTIVE MODIFIERS</b>\n" +
                             $"Spawn Rate:      {FormatMod(mods.SpawnMultiplier)}\n" +
                             $"Enemy Health:    {FormatMod(mods.HealthMultiplier)}\n" +
                             $"Enemy Damage:    {FormatMod(mods.DamageMultiplier)}\n" +
                             $"Enemy Speed:     {FormatMod(mods.SpeedMultiplier)}";
    }

    private void UpdateHistory()
    {
        if (historyText == null) return;

        var history = DdaTelemetryService.Instance.decisionHistory;
        if (history == null || history.Count == 0)
        {
            historyText.text = "<b>DECISION HISTORY</b>\nNo history recorded yet.";
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("<b>DECISION HISTORY (LATEST 20)</b>");

        // Iterate backwards to show newest first
        for (int i = history.Count - 1; i >= 0; i--)
        {
            var entry = history[i];
            sb.AppendLine($"[{entry.timestamp}] <color=orange>{entry.prevDifficulty} -> {entry.newDifficulty}</color>\n" +
                          $"  Reason: <color=#888888>{entry.reason}</color>");
        }

        historyText.text = sb.ToString();
    }

    private void UpdateGraph()
    {
        if (lineGraph == null) return;
        lineGraph.SetPoints(DdaTelemetryService.Instance.graphPoints);
    }

    public void ExportTelemetryToCsv()
    {
        if (DdaTelemetryService.Instance == null) return;

        string exportDir = Path.Combine(Application.persistentDataPath, "DdaExports");
        try
        {
            if (!Directory.Exists(exportDir))
            {
                Directory.CreateDirectory(exportDir);
            }

            string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            // 1. Export Decisions
            string decisionsPath = Path.Combine(exportDir, $"dda_decisions_{timestamp}.csv");
            using (var writer = new StreamWriter(decisionsPath, false, Encoding.UTF8))
            {
                writer.WriteLine("Timestamp,PreviousDifficulty,NewDifficulty,TriggerReason");
                foreach (var dec in DdaTelemetryService.Instance.decisionHistory)
                {
                    writer.WriteLine($"\"{dec.timestamp}\",\"{dec.prevDifficulty}\",\"{dec.newDifficulty}\",\"{dec.reason}\"");
                }
            }

            // 2. Export Graph Samples
            string graphPath = Path.Combine(exportDir, $"dda_graph_samples_{timestamp}.csv");
            using (var writer = new StreamWriter(graphPath, false, Encoding.UTF8))
            {
                writer.WriteLine("TimestampSinceStartup,PerformanceScore,DifficultyLevel");
                foreach (var pt in DdaTelemetryService.Instance.graphPoints)
                {
                    writer.WriteLine($"{pt.timestamp:F2},{pt.performanceScore:F2},{pt.difficultyLevel:F2}");
                }
            }

            Debug.Log($"<color=green>[DDA Export]</color> Telemetry exported successfully to: {exportDir}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[DDA Export] Failed to export telemetry: {ex.Message}");
        }
    }
}
