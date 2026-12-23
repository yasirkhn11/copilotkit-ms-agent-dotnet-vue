// Quickstart agent, docs.copilotkit.ai/ms-agent-dotnet/quickstart (Program.cs),
// lifted into a factory so one server can map it at many paths.
//
// HARNESS: pages that publish no agent of their own (prebuilt components,
// look-and-feel, headless UI, programmatic control, threads, voice,
// multimodal, reasoning) are served by this agent, exactly as the Quickstart
// prints it.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

internal static class QuickstartAgent
{
    public static AIAgent Create(string openAiApiKey)
    {
        var openAI = new OpenAIClient(openAiApiKey);
        return openAI.GetChatClient("gpt-6-luna")
            .AsIChatClient().AsBuilder()
            .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
                new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
            .Build()
            .AsAIAgent(name: "MyAgent", instructions: "You are a helpful assistant.");
    }
}
