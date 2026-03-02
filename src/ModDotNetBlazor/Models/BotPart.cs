using System.Text.Json.Serialization;

namespace ModDotNetBlazor.Models;

public class BotPart
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = string.Empty;

    [JsonPropertyName("file")]
    public string File { get; set; } = string.Empty;

    [JsonPropertyName("default")]
    public bool? Default { get; set; }
}
