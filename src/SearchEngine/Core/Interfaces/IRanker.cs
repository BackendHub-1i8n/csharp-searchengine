namespace SearchEngine.Core.Interfaces;

public interface IRanker
{
    double CalculateScore(IDocument document, IEnumerable<string> queryTerms, IReadOnlyDictionary<string, HashSet<string>> index);
    string Name { get; }
    string Description { get; }
}
