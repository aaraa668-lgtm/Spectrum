using System.Text.Json;

namespace Spectrum.Classes;

public sealed class ScoreEntry
{
    public string Mode { get; set; } = "";
    public int Score { get; set; }
    public DateTime Date { get; set; }
}

public static class ScoreStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SPECTRUM");
    private static readonly string FilePath = Path.Combine(Folder, "results.json");

    public static List<ScoreEntry> Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new List<ScoreEntry>();
            return JsonSerializer.Deserialize<List<ScoreEntry>>(File.ReadAllText(FilePath)) ?? new();
        }
        catch { return new List<ScoreEntry>(); }
    }

    public static void Save(string mode, int score)
    {
        Directory.CreateDirectory(Folder);
        var entries = Load();
        entries.Add(new ScoreEntry { Mode = mode, Score = score, Date = DateTime.Now });
        File.WriteAllText(FilePath, JsonSerializer.Serialize(entries.OrderByDescending(x => x.Score).Take(50),
            new JsonSerializerOptions { WriteIndented = true }));
    }
}
