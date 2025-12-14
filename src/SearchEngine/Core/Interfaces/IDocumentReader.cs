namespace SearchEngine.Core.Interfaces;

public interface IDocumentReader
{
    IDocument ReadDocument(string filePath);
    IEnumerable<IDocument> ReadDocuments(string directoryPath);
}
