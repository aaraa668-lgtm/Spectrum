using System.Text.Json;

namespace Spectrum.Classes;

public sealed class ScoreEntry
{
    public string Player { get; set; } = "Игрок";
    public string Mode { get; set; } = "";
    public int Level { get; set; } = 1;
    public int Score { get; set; }
    public int Round { get; set; }
    public int DurationSeconds { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
}

public static class GameSettings
{
    public static int Level { get; set; } = 1;
}

public static class ScoreStore
{
    private static readonly string Folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SPECTRUM");
    private static readonly string FilePath = Path.Combine(Folder, "results.json");

    public static List<ScoreEntry> Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new();
            return JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { return new(); }
    }

    public static void Save(ScoreEntry entry)
    {
        Directory.CreateDirectory(Folder);
        var entries = Load();
        entries.Add(entry);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(entries.OrderByDescending(x => x.Score).Take(100), new JsonSerializerOptions { WriteIndented = true }));
    }

    public static void Export(string path) => File.WriteAllText(path, JsonSerializer.Serialize(Load(), new JsonSerializerOptions { WriteIndented = true }));

    public static void Import(string path)
    {
        var imported = JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(path)) ?? throw new InvalidDataException("Файл не содержит списка результатов.");
        Directory.CreateDirectory(Folder);
        var merged = Load(); merged.AddRange(imported);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(merged.OrderByDescending(x => x.Score).Take(100), new JsonSerializerOptions { WriteIndented = true }));
    }
}
