using Spectre.Console;
using SearchEngine.Core.Interfaces;
using SearchEngine.Core.Models;
using SearchEngine.Indexing;
using SearchEngine.IO;
using SearchEngine.Ranking;
using SearchEngine.Search;

namespace SearchEngine;

public class Program
{
    private static IIndexer _indexer = null!;
    private static ISearcher _searcher = null!;
    private static IDocumentReader _documentReader = null!;
    private static ITextProcessor _textProcessor = null!;
    private static IRanker _currentRanker = null!;
    private static List<IRanker> _availableRankers = null!;

    private static readonly Color NeonPink = new Color(255, 0, 128);
    private static readonly Color NeonCyan = new Color(0, 255, 255);
    private static readonly Color NeonPurple = new Color(191, 0, 255);
    private static readonly Color NeonBlue = new Color(0, 191, 255);
    private static readonly Color NeonMagenta = new Color(255, 0, 255);
    private static readonly Color DarkPurple = new Color(48, 0, 48);
    private static readonly Color ElectricBlue = new Color(125, 249, 255);

    private static bool HasConsole()
    {
        try
        {
            var _ = Console.WindowHeight;
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public static void Main(string[] args)
    {
        InitializeServices();
        ShowWelcomeScreen();
        RunMainLoop();
    }

    private static void InitializeServices()
    {
        _textProcessor = new TextProcessor();
        _indexer = new HashTableIndexer(_textProcessor);
        _documentReader = new FileDocumentReader();
        
        _availableRankers = new List<IRanker>
        {
            new TermFrequencyRanker(_textProcessor),
            new TfIdfRanker(_textProcessor)
        };
        _currentRanker = _availableRankers[1];
        _searcher = new BasicSearcher(_indexer, _currentRanker, _textProcessor);
    }

    private static void ShowWelcomeScreen()
    {
        if (HasConsole())
            Console.Clear();
        
        var rule1 = new Rule()
        {
            Style = new Style(NeonPink)
        };
        AnsiConsole.Write(rule1);

        var title = new FigletText("SEARCH//ENGINE")
            .LeftJustified()
            .Color(NeonCyan);

        AnsiConsole.Write(title);

        AnsiConsole.Write(new Rule()
        {
            Style = new Style(NeonPurple)
        });

        var grid = new Grid();
        grid.AddColumn();
        grid.AddRow(new Markup($"[bold rgb(255,0,255)]◢◤ NEURAL SEARCH INTERFACE ◢◤[/]"));
        grid.AddRow(new Markup($"[rgb(0,255,255)]━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━[/]"));
        grid.AddRow(new Markup($"[dim rgb(191,0,255)]>> Quantum-indexed document retrieval system[/]"));
        grid.AddRow(new Markup($"[dim rgb(191,0,255)]>> Built with Clean Code & SOLID architecture[/]"));
        
        AnsiConsole.Write(grid);
        AnsiConsole.WriteLine();
        
        var panel = new Panel(
            new Markup($"[bold rgb(255,0,128)]▓▒░ SYSTEM STATUS ░▒▓[/]\n\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Ranking Protocol:[/] [rgb(255,0,255)]{_currentRanker.Name}[/]\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Indexed Nodes:[/] [rgb(255,0,255)]{_indexer.DocumentCount}[/]\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Neural Terms:[/] [rgb(255,0,255)]{_indexer.TermCount}[/]"))
        {
            Border = BoxBorder.Double,
            BorderStyle = new Style(NeonPink),
            Padding = new Padding(2, 1)
        };
        
        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
    }

    private static void RunMainLoop()
    {
        while (true)
        {
            var choice = ShowMainMenu();
            
            switch (choice)
            {
                case "◉ SEARCH DATABANKS":
                    SearchDocuments();
                    break;
                case "◉ INDEX DOCUMENTS":
                    IndexDocuments();
                    break;
                case "◉ VIEW INDEXED NODES":
                    ViewIndexedDocuments();
                    break;
                case "◉ CHANGE RANKING PROTOCOL":
                    ChangeRankingAlgorithm();
                    break;
                case "◉ SYSTEM STATISTICS":
                    ViewStatistics();
                    break;
                case "◉ PURGE INDEX":
                    ClearIndex();
                    break;
                case "◉ DISCONNECT":
                    ShowExitMessage();
                    return;
            }
        }
    }

    private static string ShowMainMenu()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(0,255,255)]◢ COMMAND INTERFACE ◣[/]")
        {
            Style = new Style(NeonPurple),
            Justification = Justify.Left
        });
        
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold rgb(255,0,128)]>> SELECT OPERATION:[/]")
                .PageSize(10)
                .HighlightStyle(new Style(NeonMagenta, decoration: Decoration.Bold))
                .AddChoices(new[]
                {
                    "◉ SEARCH DATABANKS",
                    "◉ INDEX DOCUMENTS",
                    "◉ VIEW INDEXED NODES",
                    "◉ CHANGE RANKING PROTOCOL",
                    "◉ SYSTEM STATISTICS",
                    "◉ PURGE INDEX",
                    "◉ DISCONNECT"
                }));
    }

    private static void SearchDocuments()
    {
        if (_indexer.DocumentCount == 0)
        {
            AnsiConsole.MarkupLine("\n[bold rgb(255,200,0)]⚠ WARNING: No documents in databank. Index required.[/]");
            AnsiConsole.MarkupLine("[dim rgb(191,0,255)]Press any key to continue...[/]");
            Console.ReadKey(true);
            return;
        }

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(0,255,255)]◢ NEURAL SEARCH ◣[/]")
        {
            Style = new Style(NeonPink)
        });

        var query = AnsiConsole.Prompt(
            new TextPrompt<string>("\n[bold rgb(255,0,255)]🔮 ENTER QUERY >>[/]")
                .PromptStyle(new Style(NeonCyan)));

        AnsiConsole.WriteLine();

        var results = new List<SearchResult>();
        
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Aesthetic)
            .SpinnerStyle(new Style(NeonMagenta))
            .Start("[rgb(0,255,255)]◈ Scanning neural pathways...[/]", ctx =>
            {
                Thread.Sleep(300);
                ctx.Status("[rgb(255,0,128)]◈ Processing quantum index...[/]");
                results = _searcher.Search(query, 10).ToList();
                Thread.Sleep(200);
            });

        DisplaySearchResults(query, results);
    }

    private static void DisplaySearchResults(string query, List<SearchResult> results)
    {
        var resultPanel = new Panel(
            new Markup($"[bold rgb(125,249,255)]▓ QUERY:[/] [rgb(255,0,255)]{Markup.Escape(query)}[/]\n" +
                      $"[bold rgb(125,249,255)]▓ MATCHES:[/] [rgb(0,255,255)]{results.Count}[/]\n" +
                      $"[bold rgb(125,249,255)]▓ PROTOCOL:[/] [rgb(255,0,128)]{_currentRanker.Name}[/]"))
        {
            Header = new PanelHeader("[bold rgb(255,0,255)] ◢◤ SEARCH RESULTS ◢◤ [/]"),
            Border = BoxBorder.Double,
            BorderStyle = new Style(NeonCyan),
            Padding = new Padding(2, 1)
        };
        
        AnsiConsole.Write(resultPanel);

        if (results.Count == 0)
        {
            AnsiConsole.MarkupLine("\n[bold rgb(255,100,0)]◈ NO MATCHING NODES FOUND[/]");
            AnsiConsole.MarkupLine("[dim rgb(191,0,255)]Try different keywords or expand the databank.[/]");
        }
        else
        {
            var table = new Table()
                .Border(TableBorder.Double)
                .BorderColor(NeonPurple)
                .AddColumn(new TableColumn("[bold rgb(0,255,255)]#[/]").Centered())
                .AddColumn(new TableColumn("[bold rgb(255,0,255)]DOCUMENT NODE[/]"))
                .AddColumn(new TableColumn("[bold rgb(0,255,255)]SCORE[/]").Centered())
                .AddColumn(new TableColumn("[bold rgb(255,0,128)]MATCHED TERMS[/]"));

            int rank = 1;
            foreach (var result in results)
            {
                var scoreColor = result.Score > 1 ? "rgb(0,255,128)" : result.Score > 0.5 ? "rgb(255,200,0)" : "rgb(255,50,50)";
                var matchedTerms = string.Join(", ", result.MatchedTerms.Take(5));
                if (result.MatchedTerms.Count > 5)
                    matchedTerms += "...";

                table.AddRow(
                    $"[bold rgb(255,0,255)]{rank}[/]",
                    $"[bold rgb(125,249,255)]{Markup.Escape(result.Document.Title)}[/]",
                    $"[{scoreColor}]{result.Score:F3}[/]",
                    $"[dim rgb(191,0,255)]{Markup.Escape(matchedTerms)}[/]"
                );
                rank++;
            }

            AnsiConsole.Write(table);

            if (results.Count > 0)
            {
                AnsiConsole.WriteLine();
                if (AnsiConsole.Confirm("[rgb(0,255,255)]◈ Access document content?[/]", false))
                {
                    var docChoice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                            .Title("[rgb(255,0,255)]>> Select node:[/]")
                            .HighlightStyle(new Style(NeonMagenta))
                            .AddChoices(results.Select(r => r.Document.Title)));

                    var selectedDoc = results.First(r => r.Document.Title == docChoice).Document;
                    ShowDocumentPreview(selectedDoc);
                }
            }
        }

        AnsiConsole.MarkupLine("\n[dim rgb(191,0,255)]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    private static void ShowDocumentPreview(IDocument document)
    {
        AnsiConsole.WriteLine();
        
        var preview = document.Content.Length > 500 
            ? document.Content[..500] + "..." 
            : document.Content;

        var panel = new Panel(Markup.Escape(preview))
        {
            Header = new PanelHeader($"[bold rgb(0,255,255)] ◢ {Markup.Escape(document.Title)} ◣ [/]"),
            Border = BoxBorder.Double,
            BorderStyle = new Style(NeonMagenta),
            Padding = new Padding(2, 1)
        };

        AnsiConsole.Write(panel);
        AnsiConsole.MarkupLine($"\n[dim rgb(125,249,255)]◈ Path: {Markup.Escape(document.FilePath)}[/]");
        AnsiConsole.MarkupLine($"[dim rgb(125,249,255)]◈ Indexed: {document.IndexedAt:yyyy-MM-dd HH:mm:ss}[/]");
    }

    private static void IndexDocuments()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(255,0,128)]◢ INDEXING PROTOCOL ◣[/]")
        {
            Style = new Style(NeonCyan)
        });

        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[rgb(255,0,255)]>> Select indexing method:[/]")
                .HighlightStyle(new Style(NeonMagenta))
                .AddChoices(new[] { "◈ Index from folder", "◈ Index single file", "◈ Index sample documents", "◈ Back" }));

        switch (choice)
        {
            case "◈ Index from folder":
                IndexFromFolder();
                break;
            case "◈ Index single file":
                IndexSingleFile();
                break;
            case "◈ Index sample documents":
                IndexSampleDocuments();
                break;
        }
    }

    private static void IndexFromFolder()
    {
        var path = AnsiConsole.Prompt(
            new TextPrompt<string>("[rgb(0,255,255)]◈ Enter folder path:[/]")
                .DefaultValue("sample_documents")
                .PromptStyle(new Style(NeonMagenta)));

        if (!Directory.Exists(path))
        {
            AnsiConsole.MarkupLine($"[bold rgb(255,50,50)]✗ ERROR: Folder not found: {Markup.Escape(path)}[/]");
            return;
        }

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Aesthetic)
            .SpinnerStyle(new Style(NeonPink))
            .Start("[rgb(0,255,255)]◈ Initializing neural indexer...[/]", ctx =>
            {
                var documents = _documentReader.ReadDocuments(path);
                foreach (var doc in documents)
                {
                    ctx.Status($"[rgb(255,0,255)]◈ Processing: {Markup.Escape(doc.Title)}[/]");
                    _indexer.IndexDocument(doc);
                    Thread.Sleep(100);
                }
            });

        AnsiConsole.MarkupLine($"[bold rgb(0,255,128)]✓ INDEXED: {Markup.Escape(path)}[/]");
        AnsiConsole.MarkupLine($"[dim rgb(125,249,255)]◈ Total nodes: {_indexer.DocumentCount} | Neural terms: {_indexer.TermCount}[/]");
    }

    private static void IndexSingleFile()
    {
        var path = AnsiConsole.Prompt(
            new TextPrompt<string>("[rgb(0,255,255)]◈ Enter file path:[/]")
                .PromptStyle(new Style(NeonMagenta)));

        if (!File.Exists(path))
        {
            AnsiConsole.MarkupLine($"[bold rgb(255,50,50)]✗ ERROR: File not found: {Markup.Escape(path)}[/]");
            return;
        }

        AnsiConsole.Status()
            .Spinner(Spinner.Known.Aesthetic)
            .SpinnerStyle(new Style(NeonPink))
            .Start("[rgb(0,255,255)]◈ Processing document...[/]", ctx =>
            {
                var doc = _documentReader.ReadDocument(path);
                _indexer.IndexDocument(doc);
            });

        AnsiConsole.MarkupLine($"[bold rgb(0,255,128)]✓ INDEXED: {Markup.Escape(path)}[/]");
    }

    private static void IndexSampleDocuments()
    {
        const string samplePath = "sample_documents";
        
        if (!Directory.Exists(samplePath))
        {
            AnsiConsole.MarkupLine("[bold rgb(255,200,0)]⚠ Sample documents folder not found.[/]");
            return;
        }

        int count = 0;
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Aesthetic)
            .SpinnerStyle(new Style(NeonMagenta))
            .Start("[rgb(0,255,255)]◈ Loading sample databank...[/]", ctx =>
            {
                var documents = _documentReader.ReadDocuments(samplePath);
                foreach (var doc in documents)
                {
                    ctx.Status($"[rgb(255,0,128)]◈ Indexing: {Markup.Escape(doc.Title)}[/]");
                    _indexer.IndexDocument(doc);
                    count++;
                    Thread.Sleep(150);
                }
            });

        AnsiConsole.MarkupLine($"[bold rgb(0,255,128)]✓ LOADED {count} SAMPLE NODES[/]");
    }

    private static void ViewIndexedDocuments()
    {
        if (_indexer.DocumentCount == 0)
        {
            AnsiConsole.MarkupLine("\n[bold rgb(255,200,0)]⚠ DATABANK EMPTY[/]");
            AnsiConsole.MarkupLine("[dim rgb(191,0,255)]Press any key to continue...[/]");
            Console.ReadKey(true);
            return;
        }

        var documents = _indexer.GetDocuments();

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(255,0,255)]◢ INDEXED NODES ◣[/]")
        {
            Style = new Style(NeonCyan)
        });
        
        var table = new Table()
            .Border(TableBorder.Double)
            .BorderColor(NeonPink)
            .Title("[bold rgb(0,255,255)]◢◤ DOCUMENT REGISTRY ◢◤[/]")
            .AddColumn(new TableColumn("[bold rgb(255,0,255)]ID[/]").Centered())
            .AddColumn(new TableColumn("[bold rgb(0,255,255)]NODE NAME[/]"))
            .AddColumn(new TableColumn("[bold rgb(255,0,128)]SIZE[/]").Centered())
            .AddColumn(new TableColumn("[bold rgb(125,249,255)]TIMESTAMP[/]").Centered());

        foreach (var (id, doc) in documents)
        {
            var size = doc.Content.Length > 1024 
                ? $"{doc.Content.Length / 1024.0:F1} KB" 
                : $"{doc.Content.Length} B";

            table.AddRow(
                $"[dim rgb(191,0,255)]{Markup.Escape(id)}[/]",
                $"[bold rgb(125,249,255)]{Markup.Escape(doc.Title)}[/]",
                $"[rgb(255,0,255)]{size}[/]",
                $"[dim rgb(0,255,255)]{doc.IndexedAt:MM/dd HH:mm}[/]"
            );
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine("\n[dim rgb(191,0,255)]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    private static void ChangeRankingAlgorithm()
    {
        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(0,255,255)]◢ RANKING PROTOCOLS ◣[/]")
        {
            Style = new Style(NeonPink)
        });

        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<IRanker>()
                .Title("[rgb(255,0,255)]>> Select ranking algorithm:[/]")
                .HighlightStyle(new Style(NeonMagenta))
                .UseConverter(r => $"◈ {r.Name} - [dim rgb(125,249,255)]{r.Description}[/]")
                .AddChoices(_availableRankers));

        _currentRanker = choice;
        _searcher = new BasicSearcher(_indexer, _currentRanker, _textProcessor);

        AnsiConsole.MarkupLine($"[bold rgb(0,255,128)]✓ PROTOCOL CHANGED: {_currentRanker.Name}[/]");
    }

    private static void ViewStatistics()
    {
        var index = _indexer.GetIndex();

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(255,0,128)]◢ SYSTEM ANALYTICS ◣[/]")
        {
            Style = new Style(NeonCyan)
        });
        
        var statsPanel = new Panel(
            new Markup($"[bold rgb(255,0,255)]▓▒░ CORE METRICS ░▒▓[/]\n\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Indexed Nodes:[/] [rgb(0,255,128)]{_indexer.DocumentCount}[/]\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Neural Terms:[/] [rgb(0,255,128)]{_indexer.TermCount}[/]\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Active Protocol:[/] [rgb(255,0,255)]{_currentRanker.Name}[/]\n" +
                      $"[rgb(0,255,255)]◈[/] [bold rgb(125,249,255)]Description:[/] [dim rgb(191,0,255)]{_currentRanker.Description}[/]"))
        {
            Header = new PanelHeader("[bold rgb(0,255,255)] ◢◤ INDEX STATISTICS ◢◤ [/]"),
            Border = BoxBorder.Double,
            BorderStyle = new Style(NeonMagenta),
            Padding = new Padding(2, 1)
        };

        AnsiConsole.Write(statsPanel);

        if (index.Count > 0)
        {
            var topTerms = index
                .OrderByDescending(kv => kv.Value.Count)
                .Take(10)
                .ToList();

            AnsiConsole.WriteLine();
            
            var chart = new BarChart()
                .Width(60)
                .Label("[bold rgb(255,0,255)]◢ TOP 10 NEURAL TERMS ◣[/]")
                .CenterLabel();

            var colors = new[] { NeonCyan, NeonPink, NeonPurple, NeonMagenta, ElectricBlue };
            int colorIndex = 0;

            foreach (var (term, docIds) in topTerms)
            {
                chart.AddItem(term, docIds.Count, colors[colorIndex % colors.Length]);
                colorIndex++;
            }

            AnsiConsole.Write(chart);
        }

        AnsiConsole.MarkupLine("\n[dim rgb(191,0,255)]Press any key to continue...[/]");
        Console.ReadKey(true);
    }

    private static void ClearIndex()
    {
        if (_indexer.DocumentCount == 0)
        {
            AnsiConsole.MarkupLine("\n[bold rgb(255,200,0)]⚠ DATABANK ALREADY EMPTY[/]");
            return;
        }

        AnsiConsole.WriteLine();
        AnsiConsole.Write(new Rule("[bold rgb(255,50,50)]◢ PURGE PROTOCOL ◣[/]")
        {
            Style = new Style(NeonPink)
        });

        if (AnsiConsole.Confirm($"[bold rgb(255,100,0)]⚠ CONFIRM: Purge {_indexer.DocumentCount} nodes from databank?[/]", false))
        {
            _indexer.ClearIndex();
            AnsiConsole.MarkupLine("[bold rgb(0,255,128)]✓ DATABANK PURGED SUCCESSFULLY[/]");
        }
    }

    private static void ShowExitMessage()
    {
        AnsiConsole.WriteLine();
        
        AnsiConsole.Write(new Rule()
        {
            Style = new Style(NeonPink)
        });

        var grid = new Grid();
        grid.AddColumn();
        grid.AddRow(new Markup($"[bold rgb(0,255,255)]◢◤ DISCONNECTING FROM NEURAL NETWORK ◢◤[/]"));
        grid.AddRow(new Markup($"[rgb(255,0,255)]━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━[/]"));
        grid.AddRow(new Markup($"[dim rgb(191,0,255)]>> Thank you for using SEARCH//ENGINE[/]"));
        grid.AddRow(new Markup($"[dim rgb(125,249,255)]>> Built with Clean Code & SOLID Architecture[/]"));
        
        AnsiConsole.Write(grid);
        
        AnsiConsole.Write(new Rule()
        {
            Style = new Style(NeonCyan)
        });
    }
}
