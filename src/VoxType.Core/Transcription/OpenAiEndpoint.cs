namespace VoxType.Core.Transcription;

public static class OpenAiEndpoint
{
    public const string AudioTranscriptionsPath = "/audio/transcriptions";

    public static bool IsChatCompletions(Uri address) =>
        address.AbsolutePath.TrimEnd('/').EndsWith("/chat/completions", StringComparison.Ordinal);

    public static bool IsAudioTranscriptions(Uri address) =>
        address.AbsolutePath.TrimEnd('/').EndsWith(AudioTranscriptionsPath, StringComparison.Ordinal);
}
