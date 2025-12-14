using SearchEngine.Core.Interfaces;

namespace SearchEngine.Ranking;

public class TermFrequencyRanker : IRanker
{
    private readonly ITextProcessor _textProcessor;

    public string Name => "Term Frequency (TF)";
    public string Description => "Ranks documents by the frequency of query terms appearing in the document.";

    public TermFrequencyRanker(ITextProcessor textProcessor)
    {
        _textProcessor = textProcessor;
    }

    public double CalculateScore(IDocument document, IEnumerable<string> queryTerms, IReadOnlyDictionary<string, HashSet<string>> index)
    {
        var combinedText = $"{document.Title} {document.Content}";
        var documentTerms = _textProcessor.Tokenize(combinedText)
            .GroupBy(t => t)
            .ToDictionary(g => g.Key, g => g.Count());

        var queryTermsList = queryTerms.ToList();
        if (queryTermsList.Count == 0)
            return 0;

        double score = 0;
        foreach (var term in queryTermsList)
        {
            if (documentTerms.TryGetValue(term, out var frequency))
            {
                score += frequency;
            }
        }

        return score / queryTermsList.Count;
    }
}
