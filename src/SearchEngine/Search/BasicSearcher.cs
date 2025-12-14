using SearchEngine.Core.Interfaces;

namespace SearchEngine.Search;

public class BasicSearcher : ISearcher
{
    private readonly IIndexer _indexer;
    private readonly IRanker _ranker;
    private readonly ITextProcessor _textProcessor;

    public BasicSearcher(IIndexer indexer, IRanker ranker, ITextProcessor textProcessor)
    {
        _indexer = indexer;
        _ranker = ranker;
        _textProcessor = textProcessor;
    }

    public IEnumerable<SearchResult> Search(string query)
    {
        return Search(query, 10);
    }

    public IEnumerable<SearchResult> Search(string query, int maxResults)
    {
        if (string.IsNullOrWhiteSpace(query))
            return Enumerable.Empty<SearchResult>();

        var queryTerms = _textProcessor.RemoveStopWords(_textProcessor.Tokenize(query)).ToList();
        
        if (queryTerms.Count == 0)
            return Enumerable.Empty<SearchResult>();

        var index = _indexer.GetIndex();
        var documents = _indexer.GetDocuments();

        var candidateDocIds = queryTerms
            .Where(term => index.ContainsKey(term))
            .SelectMany(term => index[term])
            .Distinct()
            .ToList();

        var results = new List<SearchResult>();

        foreach (var docId in candidateDocIds)
        {
            if (!documents.TryGetValue(docId, out var document))
                continue;

            var matchedTerms = queryTerms
                .Where(term => index.ContainsKey(term) && index[term].Contains(docId))
                .ToList();

            var score = _ranker.CalculateScore(document, queryTerms, index);

            results.Add(new SearchResult
            {
                Document = document,
                Score = score,
                MatchedTerms = matchedTerms
            });
        }

        return results
            .OrderByDescending(r => r.Score)
            .ThenByDescending(r => r.MatchedTerms.Count)
            .Take(maxResults);
    }
}
