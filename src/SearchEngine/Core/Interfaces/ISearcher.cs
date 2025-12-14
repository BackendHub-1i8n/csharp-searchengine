namespace SearchEngine.Core.Interfaces;

public interface ISearcher
{
    IEnumerable<SearchResult> Search(string query);
    IEnumerable<SearchResult> Search(string query, int maxResults);
}

public class SearchResult
{
    public IDocument Document { get; set; } = null!;
    public double Score { get; set; }
    public List<string> MatchedTerms { get; set; } = new();
}
