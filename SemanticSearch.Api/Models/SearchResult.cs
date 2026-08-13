namespace SemanticSearch.Api.Models
{
    public sealed class SearchResult
    {
        public string Text { get; set; } = string.Empty;

        public float Similarity { get; set; }
    }
}
