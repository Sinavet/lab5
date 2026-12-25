using Microsoft.ML;
using Microsoft.ML.Data;
namespace Feedback.Core;
public class ModelInput
{
    [ColumnName(ModelSchema.InputName), VectorType(ModelSchema.FeatureCount)]
    public float[] Features { get; set; } = new float[ModelSchema.FeatureCount];
}
public class ModelOutput
{
    [ColumnName(ModelSchema.OutputName), VectorType(1)]
    public float[] Probability { get; set; } = [];
}
public sealed class MlNetScorer : IScorer
{
    private readonly PredictionEngine<ModelInput, ModelOutput> predictor;
    public MlNetScorer(string modelPath)
    {
        MLContext context = new MLContext();
        IDataView schema = context.Data.LoadFromEnumerable(new[] { new ModelInput() });
        var pipeline = context.Transforms.ApplyOnnxModel(
            outputColumnName: ModelSchema.OutputName,
            inputColumnName: ModelSchema.InputName, modelFile: modelPath);
        var transformer = pipeline.Fit(schema);
        predictor = context.Model.CreatePredictionEngine<ModelInput, ModelOutput>(transformer);
    }
    public float Predict(float[] features)
    {
        ArgumentNullException.ThrowIfNull(features);
        if (features.Length != ModelSchema.FeatureCount)
            throw new ArgumentException($"Ожидалось {ModelSchema.FeatureCount} признаков.", nameof(features));
        ModelOutput output = predictor.Predict(new ModelInput { Features = features });
        if (output.Probability is not { Length: 1 })
            throw new InvalidDataException("ML.NET должен вернуть одно значение вероятности.");
        return output.Probability[0];
    }
    public void Dispose() => predictor.Dispose();
}
