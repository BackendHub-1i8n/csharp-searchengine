namespace SearchEngine.Core.Interfaces;

public interface IDocument
{
    string Id { get; }
    string Title { get; }
    string Content { get; }
    string FilePath { get; }
    DateTime IndexedAt { get; }
}
