using System.Text.Json.Serialization;

namespace ModDotNetBlazor.Models;

public class BotData
{
    [JsonPropertyName("antenna")]
    public List<BotPart> Antenna { get; set; } = new();

    [JsonPropertyName("arms")]
    public List<BotPart> Arms { get; set; } = new();

    [JsonPropertyName("backgrounds")]
    public List<BotPart> Backgrounds { get; set; } = new();

    [JsonPropertyName("eyes")]
    public List<BotPart> Eyes { get; set; } = new();

    [JsonPropertyName("eyewear")]
    public List<BotPart> Eyewear { get; set; } = new();

    [JsonPropertyName("gallery")]
    public List<BotPart> Gallery { get; set; } = new();

    [JsonPropertyName("headgear")]
    public List<BotPart> Headgear { get; set; } = new();

    [JsonPropertyName("legs")]
    public List<BotPart> Legs { get; set; } = new();
}
