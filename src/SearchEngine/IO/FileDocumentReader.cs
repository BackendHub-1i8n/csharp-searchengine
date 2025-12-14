using SearchEngine.Core.Interfaces;
using SearchEngine.Core.Models;

namespace SearchEngine.IO;

public class FileDocumentReader : IDocumentReader
{
    private static readonly string[] SupportedExtensions = { ".txt", ".md", ".html", ".csv" };

    public IDocument ReadDocument(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Document not found: {filePath}");

        var content = File.ReadAllText(filePath);
        var title = Path.GetFileNameWithoutExtension(filePath);
        
        return new Document(title, content, filePath);
    }

    public IEnumerable<IDocument> ReadDocuments(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
            throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");

        var files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories)
            .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));

        foreach (var file in files)
        {
            yield return ReadDocument(file);
        }
    }
}
