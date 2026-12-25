using System.Text.Json;
namespace Feedback.Core;
public sealed class HistoryStore
{
    private readonly string path;
    public HistoryStore(string historyPath) => path = historyPath;
    public string FilePath => Path.GetFullPath(path);
    public static void Validate(List<PredictionRecord>? rows)
    {
        if (rows is null) throw new InvalidDataException("В истории отсутствует список.");
        foreach (PredictionRecord? row in rows)
        {
            if (row is null || string.IsNullOrWhiteSpace(row.Text)
                || (row.Engine != "ONNX Runtime" && row.Engine != "ML.NET")
                || !float.IsFinite(row.PositiveProbability)
                || row.PositiveProbability < 0 || row.PositiveProbability > 1
                || !double.IsFinite(row.InferenceMilliseconds) || row.InferenceMilliseconds < 0
                || row.Label != (row.PositiveProbability >= 0.5f ? "Позитив" : "Негатив"))
                throw new InvalidDataException("В истории есть неверная запись.");
        }
    }
    public async Task<List<PredictionRecord>> LoadAsync(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        try
        {
            await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete, 4096, FileOptions.Asynchronous);
            var rows = await JsonSerializer.DeserializeAsync<List<PredictionRecord>>(stream,
                cancellationToken: token).ConfigureAwait(false);
            Validate(rows);
            token.ThrowIfCancellationRequested();
            return rows!;
        }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
    }
    public async Task SaveAsync(List<PredictionRecord> snapshot, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var rows = new List<PredictionRecord>(snapshot);
        Validate(rows);
        string destination = Path.GetFullPath(path);
        string directory = Path.GetDirectoryName(destination)!;
        Directory.CreateDirectory(directory);
        string temporary = Path.Combine(directory, $".{Path.GetFileName(destination)}.{Guid.NewGuid():N}.tmp");
        try
        {
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 4096, FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(stream, rows, cancellationToken: token).ConfigureAwait(false);
            }
            token.ThrowIfCancellationRequested();
            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            try { File.Delete(temporary); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
