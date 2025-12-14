using System.Text.RegularExpressions;
using SearchEngine.Core.Interfaces;

namespace SearchEngine.Core.Models;

public partial class TextProcessor : ITextProcessor
{
    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "the", "and", "or", "but", "in", "on", "at", "to", "for",
        "of", "with", "by", "from", "as", "is", "was", "are", "were", "been",
        "be", "have", "has", "had", "do", "does", "did", "will", "would", "could",
        "should", "may", "might", "must", "shall", "can", "need", "it", "its",
        "this", "that", "these", "those", "i", "you", "he", "she", "we", "they",
        "what", "which", "who", "whom", "where", "when", "why", "how", "all",
        "each", "every", "both", "few", "more", "most", "other", "some", "such",
        "no", "nor", "not", "only", "own", "same", "so", "than", "too", "very",
        "el", "la", "los", "las", "un", "una", "de", "del", "en", "con", "por",
        "para", "que", "es", "son", "se", "como", "pero", "si", "su", "sus"
    };

    public IEnumerable<string> Tokenize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return Enumerable.Empty<string>();

        return WordPattern().Matches(text)
            .Select(m => Normalize(m.Value))
            .Where(t => t.Length > 1);
    }

    public string Normalize(string term)
    {
        return term.ToLowerInvariant().Trim();
    }

    public IEnumerable<string> RemoveStopWords(IEnumerable<string> terms)
    {
        return terms.Where(t => !StopWords.Contains(t));
    }

    [GeneratedRegex(@"\b[\w]+\b", RegexOptions.Compiled)]
    private static partial Regex WordPattern();
}
