namespace SpeechBuddy.Infrastructure.Text;

public class RecognitionPostProcessor
{
    private readonly Dictionary<string, string> _replacements =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "git hub", "GitHub" },
            { "speech buddy", "SpeechBuddy" },
            { "na áudio", "NAudio" },
            { "visual studio", "Visual Studio" },
            { "c sharp", "C#" },
            { "dot net", ".NET" },
            { "asterisco", "*" }
        };

    public string Process(string text)
    {
        foreach (var replacement in _replacements)
        {
            text = text.Replace(
                replacement.Key,
                replacement.Value,
                StringComparison.OrdinalIgnoreCase);
        }

        return text;
    }
}