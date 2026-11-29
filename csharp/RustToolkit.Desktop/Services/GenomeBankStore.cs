using System.IO;
using System.Text.Json;

namespace RustToolkit.Desktop.Services;

public sealed class SavedGenome
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Genes { get; set; } = "GGYYYY";
    public string Result { get; set; } = string.Empty;
    public List<string> Parents { get; set; } = [];
    public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;

    public string Output => string.IsNullOrWhiteSpace(Result) ? Genes : Result;

    public IReadOnlyList<string> BreedingPlants =>
        Parents.Count > 0 ? Parents : [Output];
}

public sealed class GenomeBankStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _path;

    public GenomeBankStore()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RustToolkit");
        Directory.CreateDirectory(directory);
        _path = Path.Combine(directory, "genomes.json");
    }

    public IReadOnlyList<SavedGenome> Load()
    {
        try
        {
            if (!File.Exists(_path))
            {
                return [];
            }

            var genomes = JsonSerializer.Deserialize<List<SavedGenome>>(File.ReadAllText(_path), JsonOptions) ?? [];
            return genomes
                .Where(genome => !string.IsNullOrWhiteSpace(genome.Genes))
                .OrderByDescending(genome => genome.SavedAtUtc)
                .ToList();
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    public SavedGenome Save(string name, IReadOnlyList<string> parents, string result)
    {
        var genomes = Load().ToList();
        var output = GeneticsCalculator.Normalize(result);
        var breeding = parents.Select(GeneticsCalculator.Normalize).Where(genes => genes.Length == 6).ToList();
        var saved = new SavedGenome
        {
            Name = string.IsNullOrWhiteSpace(name) ? output : name.Trim(),
            Genes = output,
            Result = output,
            Parents = breeding,
            SavedAtUtc = DateTime.UtcNow,
        };
        genomes.Insert(0, saved);
        File.WriteAllText(_path, JsonSerializer.Serialize(genomes, JsonOptions));
        return saved;
    }

    public void Delete(string id)
    {
        var genomes = Load().Where(genome => genome.Id != id).ToList();
        File.WriteAllText(_path, JsonSerializer.Serialize(genomes, JsonOptions));
    }
}
