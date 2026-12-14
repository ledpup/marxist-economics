using System.Text.Json;

namespace Simulator.App;

/// <summary>The text on screen, looked up by key in a language file, so none of it is in the code.</summary>
internal sealed class Messages(string json)
{
    private readonly Dictionary<string, string> texts =
        JsonSerializer.Deserialize<Dictionary<string, string>>(json)!;

    public string Get(string key, params (string Name, string Value)[] values)
    {
        var text = texts[key];
        foreach (var (name, value) in values)
            text = text.Replace("{" + name + "}", value);
        return text;
    }
}
