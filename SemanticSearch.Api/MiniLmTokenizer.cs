using Microsoft.ML.Tokenizers;

namespace SemanticSearch.Api.AI;

public sealed class MiniLmTokenizer
{
    private readonly BertTokenizer _tokenizer;

    public MiniLmTokenizer(string vocabPath)
    {
        _tokenizer = BertTokenizer.Create(vocabPath);
    }

    public IReadOnlyList<int> Encode(string text)
    {
        return _tokenizer.EncodeToIds(text);
    }
}