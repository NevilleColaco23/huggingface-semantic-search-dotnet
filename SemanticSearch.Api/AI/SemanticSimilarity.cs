namespace SemanticSearch.Api.AI
{
    public class SemanticSimilarity
    {
        public static float CosineSimilarity(
        float[] vectorA,
        float[] vectorB)
        {
            if (vectorA.Length != vectorB.Length)
            {
                throw new ArgumentException(
                    "Vectors must have the same dimensions.");
            }

            float dotProduct = 0;

            for (var i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];
            }

            return dotProduct;
        }
    }
}
