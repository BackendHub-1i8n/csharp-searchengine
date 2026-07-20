# SearchEngine Project Context

SearchEngine is a simplified search engine built in C# (.NET 10.0) following Clean Code and SOLID principles. It provides document indexing, keyword-based search, and relevance ranking through an interactive, neon-themed CLI interface.

## Project Overview

- **Main Technology:** C# / .NET 10.0
- **UI Framework:** `Spectre.Console` for rich terminal output.
- **Architecture:** Interface-driven (SOLID) design with a focus on extensibility.
- **Core Features:**
  - Inverted index implementation using Hash Tables.
  - Relevance ranking using Term Frequency (TF) and TF-IDF algorithms.
  - Interactive CLI with search, indexing, and system analytics.

## Project Structure

```text
src/SearchEngine/
├── Core/
│   ├── Interfaces/       # SOLID-compliant interface definitions (IIndexer, IRanker, etc.)
│   └── Models/           # Domain models (Document, SearchResult)
├── Indexing/             # HashTableIndexer implementation
├── IO/                   # File system document reading
├── Ranking/              # TF and TF-IDF ranking strategies
├── Search/               # BasicSearcher orchestration
└── Program.cs            # Composition root and CLI interface
```

## Key Commands

- **Build:** `dotnet build`
- **Run:** `dotnet run --project src/SearchEngine/SearchEngine.csproj`
- **Test:** No unit tests are currently present in the repository. (TODO: Add XUnit/NUnit tests)

## Development Conventions

### Architecture & Design
- **SOLID Principles:** Strictly follow the principles documented in `docs/ARCHITECTURE.md`.
- **Dependency Inversion:** High-level modules should depend on interfaces in `src/SearchEngine/Core/Interfaces`.
- **Strategy Pattern:** Ranking algorithms must implement the `IRanker` interface to allow for runtime swapping.

### Coding Style
- **Namespaces:** Follow the `SearchEngine.<Folder>` convention.
- **UI Aesthetics:** Maintain the neon/cyberpunk theme when adding new CLI features using `Spectre.Console`. Use the color constants defined in `Program.cs` (e.g., `NeonPink`, `NeonCyan`).

### Extension Points
- **New Rankers:** Implement `IRanker` in `src/SearchEngine/Ranking`.
- **New Indexers:** Implement `IIndexer` in `src/SearchEngine/Indexing`.
- **New Document Sources:** Implement `IDocumentReader` in `src/SearchEngine/IO`.
