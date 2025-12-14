using SearchEngine.Core.Interfaces;

namespace SearchEngine.Core.Models;

public class Document : IDocument
{
    public string Id { get; }
    public string Title { get; }
    public string Content { get; }
    public string FilePath { get; }
    public DateTime IndexedAt { get; }

    public Document(string id, string title, string content, string filePath)
    {
        Id = id;
        Title = title;
        Content = content;
        FilePath = filePath;
        IndexedAt = DateTime.UtcNow;
    }

    public Document(string title, string content, string filePath)
        : this(Guid.NewGuid().ToString("N")[..8], title, content, filePath)
    {
    }
}
