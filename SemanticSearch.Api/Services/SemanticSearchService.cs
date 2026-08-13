using SemanticSearch.Api.AI;
using SemanticSearch.Api.Models;

namespace SemanticSearch.Api.Services;

public sealed class SemanticSearchService
{
    private readonly MiniLmEmbeddingService _embeddingService;

    private readonly IReadOnlyList<DocumentEmbedding> _documents;

    public SemanticSearchService(
        MiniLmEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;  //creating document embeddings in the constructor for the SemanticSearchService class which means it happens when ASP.NET creates the singleton. So basically created one and reused.

        var documents = new[]
        {
            "Kubernetes orchestrates containerized applications.",
            "ASP.NET Core is used to build web APIs.",
            "Cosmos DB is a NoSQL database."
        };

        _documents = documents
            .Select(document => new DocumentEmbedding
            {
                Text = document,
                Embedding = _embeddingService.GenerateEmbedding(document)
            })
            .ToList();
    }

    public SearchResult Search(string query)
    {
        var queryEmbedding =
            _embeddingService.GenerateEmbedding(query);

        SearchResult? bestResult = null;

        foreach (var document in _documents)
        {
            var similarity =
                SemanticSimilarity.CosineSimilarity(
                    queryEmbedding,
                    document.Embedding);

            if (bestResult is null ||
                similarity > bestResult.Similarity)
            {
                bestResult = new SearchResult
                {
                    Text = document.Text,
                    Similarity = similarity
                };
            }
        }

        return bestResult!;
    }

    private sealed class DocumentEmbedding
    {
        public string Text { get; init; } = string.Empty;

        public float[] Embedding { get; init; } = Array.Empty<float>();
    }
}