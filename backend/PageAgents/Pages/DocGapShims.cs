// HARNESS-AUTHORED SHIMS: not from the docs.
//
// Several ms-agent-dotnet pages publish agent files that call helpers no page
// defines: `ApiKeyResolver`, `AimockHeaderPolicy`, `.AsLunaChatClient()` and a
// `SharedStateAgent` wrapper. These are the minimum that lets those files
// compile unchanged. Each one is a finding of the page that uses it
// (QA-RULES §3: undefined identifiers), logged in FINDINGS.md.
//
// - ApiKeyResolver: reads OPENAI_API_KEY the way the Quickstart does.
// - AimockHeaderPolicy: plain OpenAIClientOptions (no test headers).
// - AsLunaChatClient: the chat-client chain every gpt-6-luna page prints
//   (`.AsIChatClient().AsBuilder()...ReasoningEffortLevel = new("none")...`).
// - SharedStateAgent: a pass-through DelegatingAIAgent (adds no behaviour).

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

public static class ApiKeyResolver
{
    public static string ResolveApiKey(IConfiguration configuration)
        => configuration["OPENAI_API_KEY"] ?? throw new InvalidOperationException("Set OPENAI_API_KEY");

    public static string? ResolveEndpoint(IConfiguration configuration) => null;
}

public static class AimockHeaderPolicy
{
    public static OpenAIClientOptions CreateOpenAIClientOptions(string? endpoint)
    {
        var options = new OpenAIClientOptions();
        if (endpoint is not null) options.Endpoint = new Uri(endpoint);
        return options;
    }
}

public static class LunaChatClientExtensions
{
    public static IChatClient AsLunaChatClient(this ChatClient chatClient) =>
        chatClient
            .AsIChatClient().AsBuilder()
            .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
                new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
            .Build();
}

internal sealed class SharedStateAgent(AIAgent innerAgent, JsonSerializerOptions jsonSerializerOptions, ILogger<SharedStateAgent> logger)
    : DelegatingAIAgent(innerAgent);
