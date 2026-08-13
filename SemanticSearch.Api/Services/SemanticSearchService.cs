using SemanticSearch.Api.AI;
using SemanticSearch.Api.Models;

namespace SemanticSearch.Api.Services;

public sealed class SemanticSearchService
{
    private readonly MiniLmEmbeddingService _embeddingService;

    private readonly string[] _documents =
    {
        "Kubernetes orchestrates containerized applications.",
        "ASP.NET Core is used to build web APIs.",
        "Cosmos DB is a NoSQL database."
    };

    public SemanticSearchService(
        MiniLmEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    public SearchResult Search(string query)
    {
        var queryEmbedding =
            _embeddingService.GenerateEmbedding(query);

        SearchResult? bestResult = null;

        foreach (var document in _documents)
        {
            var documentEmbedding =
                _embeddingService.GenerateEmbedding(document);

            var similarity =
                SemanticSimilarity.CosineSimilarity(
                    queryEmbedding,
                    documentEmbedding);

            if (bestResult is null ||
                similarity > bestResult.Similarity)
            {
                bestResult = new SearchResult
                {
                    Text = document,
                    Similarity = similarity
                };
            }
        }

        return bestResult!;
    }
}