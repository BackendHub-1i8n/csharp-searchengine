namespace SearchEngine.Core.Interfaces;

public interface ITextProcessor
{
    IEnumerable<string> Tokenize(string text);
    string Normalize(string term);
    IEnumerable<string> RemoveStopWords(IEnumerable<string> terms);
}
