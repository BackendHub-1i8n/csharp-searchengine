using SearchEngine.Core.Interfaces;

namespace SearchEngine.Indexing;

public class HashTableIndexer : IIndexer
{
    private readonly Dictionary<string, HashSet<string>> _invertedIndex = new();
    private readonly Dictionary<string, IDocument> _documents = new();
    private readonly ITextProcessor _textProcessor;

    public int DocumentCount => _documents.Count;
    public int TermCount => _invertedIndex.Count;

    public HashTableIndexer(ITextProcessor textProcessor)
    {
        _textProcessor = textProcessor;
    }

    public void IndexDocument(IDocument document)
    {
        if (_documents.ContainsKey(document.Id))
            RemoveDocument(document.Id);

        _documents[document.Id] = document;

        var combinedText = $"{document.Title} {document.Content}";
        var tokens = _textProcessor.Tokenize(combinedText);
        var terms = _textProcessor.RemoveStopWords(tokens);

        foreach (var term in terms)
        {
            if (!_invertedIndex.TryGetValue(term, out var docIds))
            {
                docIds = new HashSet<string>();
                _invertedIndex[term] = docIds;
            }
            docIds.Add(document.Id);
        }
    }

    public void RemoveDocument(string documentId)
    {
        if (!_documents.Remove(documentId))
            return;

        var emptyTerms = new List<string>();
        
        foreach (var (term, docIds) in _invertedIndex)
        {
            docIds.Remove(documentId);
            if (docIds.Count == 0)
                emptyTerms.Add(term);
        }

        foreach (var term in emptyTerms)
        {
            _invertedIndex.Remove(term);
        }
    }

    public void ClearIndex()
    {
        _invertedIndex.Clear();
        _documents.Clear();
    }

    public IReadOnlyDictionary<string, HashSet<string>> GetIndex() => _invertedIndex;
    public IReadOnlyDictionary<string, IDocument> GetDocuments() => _documents;
}
