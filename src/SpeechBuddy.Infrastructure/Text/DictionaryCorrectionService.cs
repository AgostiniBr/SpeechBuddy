using System.Text.Json;

namespace SpeechBuddy.Infrastructure.Text;

public class DictionaryCorrectionService
{
    private readonly Dictionary<string, string> _entries;

    public DictionaryCorrectionService(string filePath)
    {
        if (!File.Exists(filePath))
        {
            _entries = new Dictionary<string, string>();
            return;
        }

        var json = File.ReadAllText(filePath);

        _entries =
            JsonSerializer.Deserialize<
                Dictionary<string, string>>(json)
            ?? new Dictionary<string, string>();
    }

    public string Apply(string text)
    {
        foreach (var entry in _entries)
        {
            text = text.Replace(
                entry.Key,
                entry.Value,
                StringComparison.OrdinalIgnoreCase);
        }

        return text;
    }
}