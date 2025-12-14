namespace SearchEngine.Core.Interfaces;

public interface IIndexer
{
    void IndexDocument(IDocument document);
    void RemoveDocument(string documentId);
    void ClearIndex();
    IReadOnlyDictionary<string, HashSet<string>> GetIndex();
    IReadOnlyDictionary<string, IDocument> GetDocuments();
    int DocumentCount { get; }
    int TermCount { get; }
}
