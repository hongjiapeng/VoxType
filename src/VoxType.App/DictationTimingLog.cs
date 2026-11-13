#if DEBUG
using System.Diagnostics;
using System.IO;
using System.Threading.Channels;

namespace VoxType_App;

internal sealed class DictationTimingLog : IAsyncDisposable
{
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly DateTimeOffset startedAt = DateTimeOffset.Now;
    private readonly Channel<(long Timestamp, string Event)> events = Channel.CreateBounded<(long, string)>(
        new BoundedChannelOptions(256) { SingleReader = true, FullMode = BoundedChannelFullMode.DropOldest });
    private readonly Task writer;

    public DictationTimingLog(string settingsPath)
    {
        writer = Task.Run(() => WriteAsync(settingsPath));
        Record("app.start");
    }

    public void Record(string name, long? timestamp = null) =>
        events.Writer.TryWrite((timestamp ?? Stopwatch.GetTimestamp(), name));

    private async Task WriteAsync(string settingsPath)
    {
        try
        {
            string directory;
            try { directory = Path.Combine(Windows.Storage.ApplicationData.Current.LocalCacheFolder.Path, "VoxType"); }
            catch { directory = Path.GetDirectoryName(settingsPath)!; }
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "dictation-timing.log");
            await using var file = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read, 4096, FileOptions.Asynchronous);
            await using var output = new StreamWriter(file);
            await foreach (var (timestamp, name) in events.Reader.ReadAllAsync())
            {
                TimeSpan elapsed = Stopwatch.GetElapsedTime(origin, timestamp);
                await output.WriteLineAsync(FormattableString.Invariant($"{startedAt + elapsed:O} +{elapsed.TotalMilliseconds:F1}ms {name}"));
                await output.FlushAsync();
            }
        }
        catch (Exception ex) { Debug.WriteLine($"Dictation timing log unavailable: {ex.GetType().Name}"); }
        finally { events.Writer.TryComplete(); }
    }

    public async ValueTask DisposeAsync()
    {
        events.Writer.TryComplete();
        await writer.ConfigureAwait(false);
    }
}
#endif
