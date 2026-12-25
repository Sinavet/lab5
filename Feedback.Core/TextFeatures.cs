using System.Text.Json;
using System.Text.RegularExpressions;
namespace Feedback.Core;
public sealed class TextFeatures
{
    private readonly string[] vocabulary;
    public TextFeatures(string vocabularyPath)
    {
        vocabulary = JsonSerializer.Deserialize<string[]>(File.ReadAllText(vocabularyPath))
            ?? throw new InvalidDataException("Словарь отсутствует.");
        if (vocabulary.Length != ModelSchema.FeatureCount || vocabulary.Any(string.IsNullOrWhiteSpace)
            || vocabulary.Distinct(StringComparer.Ordinal).Count() != vocabulary.Length)
            throw new InvalidDataException("Словарь не соответствует подготовленной модели.");
    }
    public PreparedText Prepare(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        string lowered = text.ToLowerInvariant().Replace('ё', 'е');
        string[] words = Regex.Matches(lowered, "[a-zа-я]+").Select(match => match.Value).ToArray();
        var present = words.ToHashSet(StringComparer.Ordinal);
        var known = new List<string>();
        var vector = new float[vocabulary.Length];
        for (int i = 0; i < vocabulary.Length; i++)
        {
            if (!present.Contains(vocabulary[i])) continue;
            known.Add(vocabulary[i]);
            vector[i] = 1f;
        }
        if (known.Count == 0)
            throw new ArgumentException("В отзыве нет слов из словаря модели.");
        return new PreparedText
        {
            Normalized = string.Join(" ", words),
            Words = words,
            KnownWords = known.ToArray(),
            Features = vector
        };
    }
}
