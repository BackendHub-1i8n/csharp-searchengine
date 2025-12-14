using SearchEngine.Core.Interfaces;

namespace SearchEngine.Ranking;

public class TfIdfRanker : IRanker
{
    private readonly ITextProcessor _textProcessor;

    public string Name => "TF-IDF";
    public string Description => "Term Frequency-Inverse Document Frequency ranking for better relevance.";

    public TfIdfRanker(ITextProcessor textProcessor)
    {
        _textProcessor = textProcessor;
    }

    public double CalculateScore(IDocument document, IEnumerable<string> queryTerms, IReadOnlyDictionary<string, HashSet<string>> index)
    {
        var combinedText = $"{document.Title} {document.Content}";
        var documentTerms = _textProcessor.Tokenize(combinedText)
            .GroupBy(t => t)
            .ToDictionary(g => g.Key, g => g.Count());

        var totalTerms = documentTerms.Values.Sum();
        if (totalTerms == 0)
            return 0;

        var totalDocuments = index.Values
            .SelectMany(ids => ids)
            .Distinct()
            .Count();

        if (totalDocuments == 0)
            return 0;

        double score = 0;
        var queryTermsList = queryTerms.ToList();

        foreach (var term in queryTermsList)
        {
            var tf = documentTerms.TryGetValue(term, out var freq) ? (double)freq / totalTerms : 0;
            
            var docsWithTerm = index.TryGetValue(term, out var docIds) ? docIds.Count : 0;
            var idf = docsWithTerm > 0 ? Math.Log((double)totalDocuments / docsWithTerm) + 1 : 0;

            score += tf * idf;
        }

        return score;
    }
}
