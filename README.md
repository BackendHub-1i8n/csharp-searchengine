# 🔮 SEARCH//ENGINE

[![.NET 10.0](https://img.shields.io/badge/.NET-10.0-blueviolet.svg)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![Clean Code](https://img.shields.io/badge/Architecture-SOLID-cyan.svg)](#architecture)
[![License: MIT](https://img.shields.io/badge/License-MIT-magenta.svg)](LICENSE)

A high-performance, simplified search engine built with **C#** and **.NET 10.0**. This project demonstrates the application of **SOLID principles** and **Clean Code** to build an extensible, interface-driven document indexing and retrieval system.

> "Quantum-indexed document retrieval in a cyberpunk interface."

---

## 🚀 Key Features

- **⚡ High-Speed Indexing**: Utilizes an Inverted Index (Hash Table) for $O(1)$ average-case keyword lookups.
- **🧠 Neural Ranking Protocols**: Supports multiple ranking strategies:
  - **TF (Term Frequency)**: Basic relevance based on term counts.
  - **TF-IDF**: Advanced scoring considering term rarity across the entire databank.
- **🎨 Aesthetic CLI**: A rich, interactive terminal interface powered by `Spectre.Console` with neon themes, progress spinners, and data visualizations.
- **📂 Flexible IO**: Capable of indexing single files, entire directories, or provided sample databanks.
- **📊 System Analytics**: Real-time visualization of index statistics and top neural terms via bar charts.

---

## 🏛 Architecture & Design

This project is a showcase of **SOLID** software design:

- **Single Responsibility (SRP)**: Distinct components for reading (`IO`), indexing (`Indexing`), ranking (`Ranking`), and processing (`Core`).
- **Open/Closed (OCP)**: New ranking algorithms or indexing structures can be added by implementing interfaces without modifying existing search logic.
- **Dependency Inversion (DIP)**: High-level search orchestration depends on abstractions (`IIndexer`, `IRanker`), not concrete implementations.
- **Strategy Pattern**: Ranking algorithms are interchangeable strategies that can be swapped at runtime.

### Project Structure

```text
src/SearchEngine/
├── Core/               # Abstractions & Shared Models
│   ├── Interfaces/     # Contract definitions (IIndexer, IRanker, ISearcher)
│   └── Models/         # Domain entities (Document, SearchResult)
├── Indexing/           # Data structure implementations (HashTableIndexer)
├── IO/                 # Persistence & File Access
├── Ranking/            # Computational algorithms (TF-IDF)
├── Search/             # Search logic orchestration
└── Program.cs          # Composition Root & UI Loop
```

---

## 🛠 Setup & Installation

### Prerequisites
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Clone & Run
1. **Clone the repository**:
   ```bash
   git clone https://github.com/your-username/csharp-searchengine.git
   cd csharp-searchengine
   ```

2. **Build the project**:
   ```bash
   dotnet build
   ```

3. **Launch the interface**:
   ```bash
   dotnet run --project src/SearchEngine/SearchEngine.csproj
   ```

---

## 🕹 Usage Guide

1.  **Index Documents**: Select `◉ INDEX DOCUMENTS` from the menu. You can point it to the provided `sample_documents` folder.
2.  **Search**: Use `◉ SEARCH DATABANKS` to query the index. Terms are automatically normalized and scored.
3.  **Analyze**: View `◉ SYSTEM STATISTICS` to see the distribution of terms and index health.
4.  **Configure**: Change the `◉ CHANGE RANKING PROTOCOL` on the fly to see how it affects search relevance.

---

## 🧪 Development & Extension

### Adding a New Ranking Algorithm
1. Create a new class in `src/SearchEngine/Ranking/`.
2. Implement the `IRanker` interface.
3. Register it in `Program.cs`'s `InitializeServices` method.

### Running Tests
*(Note: Test suite is currently under development)*
```bash
dotnet test
```

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

<p align="center">
  <i>Built with ❤️ for Clean Code enthusiasts.</i>
</p>
