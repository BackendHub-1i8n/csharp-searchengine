# SearchEngine Architecture Documentation

## Overview

SearchEngine is a simplified search engine built in C# following Clean Code principles and SOLID architecture. It provides document indexing, keyword-based search, and relevance ranking through a beautiful interactive CLI interface.

## Project Structure

```
src/SearchEngine/
├── Core/
│   ├── Interfaces/       # SOLID-compliant interface definitions
│   │   ├── IDocument.cs
│   │   ├── IDocumentReader.cs
│   │   ├── IIndexer.cs
│   │   ├── IRanker.cs
│   │   ├── ISearcher.cs
│   │   └── ITextProcessor.cs
│   └── Models/           # Domain models
│       ├── Document.cs
│       └── TextProcessor.cs
├── Indexing/             # Document indexing implementations
│   └── HashTableIndexer.cs
├── IO/                   # File I/O operations
│   └── FileDocumentReader.cs
├── Ranking/              # Ranking algorithm implementations
│   ├── TermFrequencyRanker.cs
│   └── TfIdfRanker.cs
├── Search/               # Search functionality
│   └── BasicSearcher.cs
└── Program.cs            # Interactive CLI application
```

## SOLID Principles Applied

### Single Responsibility Principle (SRP)
Each class has a single, well-defined responsibility:
- `FileDocumentReader` - Only reads documents from the filesystem
- `HashTableIndexer` - Only manages the inverted index
- `BasicSearcher` - Only performs search operations
- `TextProcessor` - Only handles text tokenization and normalization

### Open/Closed Principle (OCP)
The system is open for extension but closed for modification:
- New ranking algorithms can be added by implementing `IRanker`
- New indexing strategies can be added by implementing `IIndexer`
- New document sources can be added by implementing `IDocumentReader`

### Liskov Substitution Principle (LSP)
All implementations are substitutable for their interfaces:
- `TermFrequencyRanker` and `TfIdfRanker` both implement `IRanker`
- Any `IRanker` implementation can be used interchangeably

### Interface Segregation Principle (ISP)
Interfaces are specific and focused:
- `IIndexer` - Document indexing operations only
- `ISearcher` - Search operations only
- `IRanker` - Ranking calculations only
- `IDocumentReader` - Document reading only

### Dependency Inversion Principle (DIP)
High-level modules depend on abstractions:
- `BasicSearcher` depends on `IIndexer`, `IRanker`, `ITextProcessor`
- `Program` creates concrete implementations and injects them

## Data Structures

### Inverted Index (Hash Table)
The `HashTableIndexer` uses a `Dictionary<string, HashSet<string>>` as an inverted index:
- **Key**: Normalized term (word)
- **Value**: Set of document IDs containing the term

**Justification**: Hash tables provide O(1) average-case lookup time, making keyword searches extremely fast. The inverted index pattern is the industry standard for search engines.

### Document Storage
Documents are stored in a `Dictionary<string, IDocument>`:
- **Key**: Document ID
- **Value**: Document object with metadata

## Ranking Algorithms

### Term Frequency (TF)
Simple frequency-based ranking:
```
Score = Σ(frequency of each query term in document) / number of query terms
```

### TF-IDF (Term Frequency - Inverse Document Frequency)
More sophisticated relevance scoring:
```
TF = (term frequency in document) / (total terms in document)
IDF = log(total documents / documents containing term) + 1
Score = Σ(TF × IDF) for each query term
```

**Justification**: TF-IDF balances term frequency with term rarity, giving higher scores to documents with unique, relevant terms rather than common words.

## Design Patterns

### Strategy Pattern
Ranking algorithms implement the Strategy pattern:
- `IRanker` defines the strategy interface
- `TermFrequencyRanker` and `TfIdfRanker` are concrete strategies
- Algorithms can be swapped at runtime without changing search logic

### Factory Pattern (Implicit)
The `Program` class acts as a composition root, creating and wiring dependencies:
- Creates appropriate implementations based on configuration
- Enables easy substitution of implementations for testing

## CLI Features (Spectre.Console)

- **Figlet banners** for application title
- **Styled panels** for information display
- **Interactive menus** with keyboard navigation
- **Progress spinners** for loading states
- **Colored tables** for search results
- **Bar charts** for index statistics
- **Confirmation prompts** for destructive actions

## Extensibility Points

1. **Add new ranking algorithms**: Implement `IRanker` interface
2. **Add new index structures**: Implement `IIndexer` (e.g., Trie-based)
3. **Support new file formats**: Extend `FileDocumentReader` or create new `IDocumentReader`
4. **Add search features**: Extend `ISearcher` for phrase matching, fuzzy search, etc.
