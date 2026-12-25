using Microsoft.ML.OnnxRuntime;
namespace Feedback.Core;
public sealed class OnnxScorer : IScorer
{
    private readonly InferenceSession session;
    public OnnxScorer(string modelPath)
    {
        session = new InferenceSession(modelPath);
        try
        {
            if (!session.InputMetadata.TryGetValue(ModelSchema.InputName, out NodeMetadata? input)
                || !input.Dimensions.SequenceEqual(new[] { 1, ModelSchema.FeatureCount })
                || input.ElementType != typeof(float)
                || !session.OutputMetadata.TryGetValue(ModelSchema.OutputName, out NodeMetadata? output)
                || output.ElementType != typeof(float)
                || !output.Dimensions.SequenceEqual(new[] { 1, 1 }))
                throw new InvalidDataException("Имена или размеры входа модели не совпадают с заданием.");
        }
        catch { session.Dispose(); throw; }
    }
    public float Predict(float[] features)
    {
        ArgumentNullException.ThrowIfNull(features);
        if (features.Length != ModelSchema.FeatureCount)
            throw new ArgumentException($"Ожидалось {ModelSchema.FeatureCount} признаков.", nameof(features));
        using var tensor = OrtValue.CreateTensorValueFromMemory(features, new long[] { 1, ModelSchema.FeatureCount });
        using var options = new RunOptions();
        using var outputs = session.Run(options, new[] { ModelSchema.InputName }, new[] { tensor },
            new[] { ModelSchema.OutputName });
        var values = outputs.Single().GetTensorDataAsSpan<float>();
        if (values.Length != 1) throw new InvalidDataException("Ожидалось одно значение вероятности.");
        return values[0];
    }
    public void Dispose() => session.Dispose();
}
