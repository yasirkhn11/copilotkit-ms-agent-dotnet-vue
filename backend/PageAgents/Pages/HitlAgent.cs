// Human in the Loop: docs.copilotkit.ai/ms-agent-dotnet/human-in-the-loop (Program.cs).
// Verbatim agent ("frontend tools are automatically available").
// HARNESS: lifted into a factory, mapped at /human-in-the-loop.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

internal static class HitlAgent
{
    public static AIAgent Create(string openAiApiKey)
    {
        // Create the agent - frontend tools are automatically available
        var agent = new OpenAIClient(openAiApiKey)
            .GetChatClient("gpt-6-luna")
            .AsIChatClient().AsBuilder()
            .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
                new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
            .Build()
            .AsAIAgent(name: "AGUIAssistant", instructions: "You are a helpful assistant.");
        return agent;
    }
}
