using Microsoft.ML.OnnxRuntime;

namespace SemanticSearch.Api.AI
{
    public class ModelInspector
    {
        public static void Inspect(string modelPath)
        {
            using var session = new InferenceSession(modelPath);

            Console.WriteLine("MODEL INPUTS:");

            foreach (var input in session.InputMetadata)
            {
                Console.WriteLine(
                    $"{input.Key} | Type: {input.Value.ElementType} | Dimensions: {string.Join(", ", input.Value.Dimensions)}");
            }

            Console.WriteLine();

            Console.WriteLine("MODEL OUTPUTS:");

            foreach (var output in session.OutputMetadata)
            {
                Console.WriteLine(
                    $"{output.Key} | Type: {output.Value.ElementType} | Dimensions: {string.Join(", ", output.Value.Dimensions)}");
            }
        }
    }
}
