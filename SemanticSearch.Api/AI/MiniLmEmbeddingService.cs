using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace SemanticSearch.Api.AI;

public sealed class MiniLmEmbeddingService : IDisposable
{
    private readonly InferenceSession _session;
    private readonly MiniLmTokenizer _tokenizer;

    public MiniLmEmbeddingService(string modelPath, string vocabPath)
    {
        _session = new InferenceSession(modelPath);
        _tokenizer = new MiniLmTokenizer(vocabPath);
    }

    public float[] GenerateEmbedding(string text)
    {
        var tokenIds = _tokenizer.Encode(text);

        var sequenceLength = tokenIds.Count;

        var inputIds = new DenseTensor<long>(
            tokenIds.Select(x => (long)x).ToArray(),
            new[] { 1, sequenceLength });

        var attentionMask = new DenseTensor<long>(
            Enumerable.Repeat(1L, sequenceLength).ToArray(),
            new[] { 1, sequenceLength });

        var tokenTypeIds = new DenseTensor<long>(
            new long[sequenceLength],
            new[] { 1, sequenceLength });

        var inputs = new List<NamedOnnxValue>
        {
            NamedOnnxValue.CreateFromTensor("input_ids", inputIds),
            NamedOnnxValue.CreateFromTensor("attention_mask", attentionMask),
            NamedOnnxValue.CreateFromTensor("token_type_ids", tokenTypeIds)
        };

        using var results = _session.Run(inputs);

        var output = results
            .First(x => x.Name == "last_hidden_state")
            .AsTensor<float>();

        var embedding = MeanPooling(
            output,
            attentionMask,
            sequenceLength);

        Normalize(embedding);

        return embedding;
    }

    private static float[] MeanPooling(
        Tensor<float> output,
        DenseTensor<long> attentionMask,
        int sequenceLength)
    {
        const int embeddingSize = 384;

        var embedding = new float[embeddingSize];

        float tokenCount = 0;

        for (var token = 0; token < sequenceLength; token++)
        {
            if (attentionMask[0, token] == 0)
                continue;

            tokenCount++;

            for (var dimension = 0; dimension < embeddingSize; dimension++)
            {
                embedding[dimension] += output[0, token, dimension];
            }
        }

        for (var dimension = 0; dimension < embeddingSize; dimension++)
        {
            embedding[dimension] /= tokenCount;
        }

        return embedding;
    }

    private static void Normalize(float[] embedding)
    {
        var magnitude = Math.Sqrt(
            embedding.Sum(x => x * x));

        for (var i = 0; i < embedding.Length; i++)
        {
            embedding[i] /= (float)magnitude;
        }
    }

    public void Dispose()
    {
        _session.Dispose();
    }
}