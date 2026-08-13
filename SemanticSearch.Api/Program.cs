using SemanticSearch.Api.AI;
using SemanticSearch.Api.Models;
using SemanticSearch.Api.Services;

var builder = WebApplication.CreateBuilder(args);

var modelDirectory = Path.Combine(
    builder.Environment.ContentRootPath,
    "AI",
    "all-MiniLM-L6-v2");

var modelPath = Path.Combine(
    modelDirectory,
    "model.onnx");

var vocabPath = Path.Combine(
    modelDirectory,
    "vocab.txt");

builder.Services.AddSingleton(
    new MiniLmEmbeddingService(
        modelPath,
        vocabPath));

builder.Services.AddSingleton<SemanticSearchService>();

var app = builder.Build();

app.MapGet("/", () => "Semantic Search API is running.");

app.MapPost(
    "/search",
    (SearchRequest request,
     SemanticSearchService searchService) =>
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return Results.BadRequest(
                new
                {
                    message = "Query is required."
                });
        }

        var result =
            searchService.Search(request.Query);

        return Results.Ok(result);
    });

app.Run();