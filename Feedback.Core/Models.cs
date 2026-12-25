using System.Text.Json.Serialization;
namespace Feedback.Core;
public static class ModelSchema
{
    public const int FeatureCount = 79;
    public const string InputName = "features";
    public const string OutputName = "probability";
}
public enum EngineKind { OnnxRuntime, MlNet }
public class PreparedText
{
    public string Normalized { get; set; } = "";
    public string[] Words { get; set; } = [];
    public string[] KnownWords { get; set; } = [];
    public float[] Features { get; set; } = [];
}
public class PredictionRecord
{
    public string Text { get; init; } = "";
    public string Normalized { get; init; } = "";
    public string KnownWords { get; init; } = "";
    public string Engine { get; init; } = "";
    public string Label { get; init; } = "";
    [JsonRequired] public float PositiveProbability { get; init; }
    [JsonRequired] public double InferenceMilliseconds { get; init; }
    [JsonIgnore] public string FeatureSummary =>
        $"Текст: {Normalized}  |  Слова словаря: {KnownWords}  |  Вход: 1 × {ModelSchema.FeatureCount}";
    [JsonIgnore] public float Confidence => Math.Max(PositiveProbability, 1 - PositiveProbability);
    [JsonIgnore] public string Summary => $"{Label}, p = {PositiveProbability:F6}, уверенность {Confidence:P1}, {InferenceMilliseconds:F4} мс, {Engine}";
}
public class Sample
{
    public string Text { get; set; } = "";
    public string Expected { get; set; } = "";
    public float PositiveProbability { get; set; }
}
public class WorkProgress
{
    public string DebugText { get; init; } = "";
    public int Done { get; set; }
    public int Total { get; set; }
    public int Percent => Total == 0 ? 0 : (int)(100L * Done / Total);
}
public interface IScorer : IDisposable
{
    float Predict(float[] features);
}
