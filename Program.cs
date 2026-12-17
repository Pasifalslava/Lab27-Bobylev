using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

Directory.CreateDirectory("data");
string examplePath = Path.Combine("data", "example-results.json");

Dictionary<string, int> resultsExample = new Dictionary<string, int>
{
    { "анна", 80 },
    { "борис", 90 }
};

SaveResults(examplePath, resultsExample);
Dictionary<string, int> restoredResults = LoadResults(examplePath);

Console.WriteLine($"Загружено пар: {restoredResults.Count}");
Console.WriteLine($"Результат анны: {restoredResults["анна"]}");

void SaveResults(string path, Dictionary<string, int> results)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(path, json, Encoding.UTF8);
}

Dictionary<string, int> LoadResults(string path)
{
    string json = File.ReadAllText(path, Encoding.UTF8);

    Dictionary<string, int> results =
        JsonSerializer.Deserialize<Dictionary<string, int>>(json)
        ?? throw new JsonException("Ожидается объект результатов, а не null");

    foreach (KeyValuePair<string, int> entry in results)
    {
        if (entry.Key.Length == 0 ||
            entry.Key != entry.Key.Trim().ToLowerInvariant() ||
            entry.Value < 0 || entry.Value > 100)
        {
            throw new InvalidDataException("Недопустимое имя или результат в журнале");
        }
    }

    return results;
}

