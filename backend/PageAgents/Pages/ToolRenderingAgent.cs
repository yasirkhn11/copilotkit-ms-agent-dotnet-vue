// Tool Rendering: docs.copilotkit.ai/ms-agent-dotnet/generative-ui/tool-rendering
//
// The page's "agent/Program.cs" is a 540-line sales demo that cannot be built:
// it calls MapAGUI (no Hosting.AGUI release has it), d5ParityFactory,
// AimockHeaderMiddleware, CvdiagInstrumentationMiddleware and a dozen other
// factories the page never defines, and the listing stops inside GetWeather.
//
// HARNESS-AUTHORED: an agent with only the page's `get_weather` tool. The
// method's description and body are the page's lines; `WeatherInfo` (never
// printed) is declared with the fields that body sets.

using System.ComponentModel;
using System.Text.Json.Serialization;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

internal static class ToolRenderingAgent
{
    [Description("Get the weather for a given location. Ensure location is fully spelled out.")]
    private static WeatherInfo GetWeather([Description("The location to get the weather for")] string location)
    {
        return new()
        {
            City = location,
            Temperature = 20,
            Conditions = "sunny",
            Humidity = 50,
            WindSpeed = 10,
            FeelsLike = 25
        };
    }

    public static AIAgent Create(OpenAIClient openAI) =>
        new ChatClientAgent(
            openAI.GetChatClient("gpt-6-luna").AsLunaChatClient(),
            name: "ToolRenderingAgent",
            instructions: "You are a helpful assistant. Use your tools when they fit the request.",
            tools: [AIFunctionFactory.Create(GetWeather, name: "get_weather")]);
}

public record WeatherInfo // HARNESS: not printed by the page
{
    [JsonPropertyName("city")] public string City { get; init; } = "";
    [JsonPropertyName("temperature")] public int Temperature { get; init; }
    [JsonPropertyName("conditions")] public string Conditions { get; init; } = "";
    [JsonPropertyName("humidity")] public int Humidity { get; init; }
    [JsonPropertyName("wind_speed")] public int WindSpeed { get; init; }
    [JsonPropertyName("feels_like")] public int FeelsLike { get; init; }
}
