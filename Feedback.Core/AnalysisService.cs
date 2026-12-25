using System.Diagnostics;
namespace Feedback.Core;
public sealed class AnalysisService : IDisposable
{
    private readonly string assets;
    private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
    private TextFeatures? features;
    private IScorer? onnx;
    private IScorer? mlNet;
    private bool disposed;
    public AnalysisService(string assetsFolder) => assets = assetsFolder;
    private IScorer GetScorer(EngineKind kind)
    {
        string path = Path.Combine(assets, "Sentiment.onnx");
        if (kind == EngineKind.OnnxRuntime) return onnx ??= new OnnxScorer(path);
        return mlNet ??= new MlNetScorer(path);
    }
    public async Task<List<PredictionRecord>> AnalyzeAsync(string[] texts, EngineKind kind,
        bool observationMode, IProgress<WorkProgress>? progress, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(texts);
        if (texts.Length == 0) throw new ArgumentException("Список отзывов пуст.", nameof(texts));
        string[] batch = (string[])texts.Clone();
        await gate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            return await Task.Run(async () =>
            {
                token.ThrowIfCancellationRequested();
                features ??= new TextFeatures(Path.Combine(assets, "Vocabulary.json"));
                IScorer scorer = GetScorer(kind);
                string engineName = kind == EngineKind.OnnxRuntime ? "ONNX Runtime" : "ML.NET";
                var records = new List<PredictionRecord>(batch.Length);
                foreach (string text in batch)
                {
                    token.ThrowIfCancellationRequested();
                    PreparedText prepared = features.Prepare(text);
                    var watch = Stopwatch.StartNew();
                    float probability = scorer.Predict(prepared.Features);
                    watch.Stop();
                    token.ThrowIfCancellationRequested();
                    if (!float.IsFinite(probability) || probability < 0f || probability > 1f)
                        throw new InvalidDataException("Модель вернула недопустимую вероятность.");
                    var row = new PredictionRecord
                    {
                        Text = text,
                        Normalized = prepared.Normalized,
                        KnownWords = string.Join(", ", prepared.KnownWords),
                        Engine = engineName,
                        Label = probability >= 0.5f ? "Позитив" : "Негатив",
                        PositiveProbability = probability,
                        InferenceMilliseconds = watch.Elapsed.TotalMilliseconds
                    };
                    records.Add(row);
                    progress?.Report(new WorkProgress
                    {
                        Done = records.Count,
                        Total = batch.Length,
                        DebugText = row.FeatureSummary
                    });
                    if (observationMode) await Task.Delay(100, token).ConfigureAwait(false);
                }
                token.ThrowIfCancellationRequested();
                return records;
            }, token).ConfigureAwait(false);
        }
        finally
        {
            gate.Release();
        }
    }
    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        onnx?.Dispose(); mlNet?.Dispose(); gate.Dispose();
    }
}
