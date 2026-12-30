using System;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Reads and writes the save file. The previous save is kept as a backup,
/// and a damaged file is renamed, never deleted. A file that cannot be opened is not touched.
/// </summary>
public sealed class SaveFileStore
{
    private const string FileName = "save-v2.json";
    private const string BackupFileName = "save-v2.backup.json";

    private readonly string directory;
    private bool hasUntouchableSave;

    public SaveFileStore(string directory)
    {
        this.directory = directory;
    }

    public string SavePath => Path.Combine(directory, FileName);
    public string BackupPath => Path.Combine(directory, BackupFileName);

    public bool Save(GameSaveData data)
    {
        if (hasUntouchableSave)
        {
            Debug.LogError($"SaveFileStore: The game could not be saved, because an existing save in '{directory}' could not be opened. Restart the game to try again.");
            return false;
        }

        string tempPath = SavePath + ".tmp";

        try
        {
            Directory.CreateDirectory(directory);
            WriteToDisk(tempPath, JsonUtility.ToJson(data, true));

            if (File.Exists(SavePath))
            {
                File.Replace(tempPath, SavePath, BackupPath);
            }
            else
            {
                File.Move(tempPath, SavePath);
            }

            return true;
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
        {
            Debug.LogError($"SaveFileStore: The game could not be saved to '{SavePath}'. {exception.Message}");
            return false;
        }
    }

    /// <returns>The newest readable save, or null when there is none.</returns>
    public GameSaveData Load()
    {
        return LoadFile(SavePath) ?? LoadFile(BackupPath);
    }

    private static void WriteToDisk(string path, string text)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(text);
        using FileStream stream = new FileStream(path, FileMode.Create, FileAccess.Write);
        stream.Write(bytes, 0, bytes.Length);
        // Without this, a power loss after the swap could leave an empty save.
        stream.Flush(true);
    }

    private GameSaveData LoadFile(string path)
    {
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(File.ReadAllText(path));
            if (IsValid(data))
            {
                return data;
            }
        }
        catch (ArgumentException)
        {
            // Not valid JSON. Handled below together with unusable content.
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
        {
            // Another program may be holding the file. It can still contain good progress, so it stays where it is.
            hasUntouchableSave = true;
            Debug.LogError($"SaveFileStore: '{path}' could not be read, because it could not be opened. {exception.Message}");
            return null;
        }

        SetAside(path);
        return null;
    }

    private static bool IsValid(GameSaveData data)
    {
        return data != null
            && data.version == GameSaveData.CurrentVersion
            && (!data.hasPlayer || (data.stats != null && data.stats.level >= 0f));
    }

    private void SetAside(string path)
    {
        string damagedPath = $"{path}.damaged-{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}";

        try
        {
            File.Move(path, damagedPath);
            Debug.LogError($"SaveFileStore: '{path}' could not be read. It was kept as '{damagedPath}'.");
        }
        catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
        {
            hasUntouchableSave = true;
            Debug.LogError($"SaveFileStore: '{path}' could not be read or renamed. {exception.Message}");
        }
    }
}
