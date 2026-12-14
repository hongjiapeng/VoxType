using System.Text.Json;
using System.Text.Json.Nodes;

namespace VoxType.Core.Transcription;

public static class OpenAiAudioContent
{
    internal const int MaximumTemplateLength = 8192;
    private const string Placeholder = "{{audio}}";
    private const string DefaultTemplate = """{"type":"input_audio","input_audio":{"data":"{{audio}}"}}""";

    public static JsonObject Parse(string template, out JsonValue audioValue)
    {
        if (string.IsNullOrWhiteSpace(template)) template = DefaultTemplate;
        JsonObject? content;
        JsonValue[] slots;
        try
        {
            content = JsonNode.Parse(template) as JsonObject;
            slots = FindAudioValues(content).Take(2).ToArray();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            throw new ArgumentException("音频内容 JSON 格式无效，请检查字段名、引号和逗号。");
        }
        if (content is null) throw new ArgumentException("音频内容需要是一个 JSON 对象。");
        if (slots.Length != 1) throw new ArgumentException("请在音频内容 JSON 中填入一个字符串值 \"{{audio}}\"。");

        audioValue = slots[0];
        return content;
    }

    private static IEnumerable<JsonValue> FindAudioValues(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<string>(out var text) && text == Placeholder)
            yield return value;

        IEnumerable<JsonNode?> children = node switch
        {
            JsonObject obj => obj.Select(field => field.Value),
            JsonArray array => array,
            _ => []
        };
        foreach (var child in children)
            foreach (var slot in FindAudioValues(child))
                yield return slot;
    }
}
