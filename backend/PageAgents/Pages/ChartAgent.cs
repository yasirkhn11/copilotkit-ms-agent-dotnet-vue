// Frontend Tools / Components as Tools: docs.copilotkit.ai/ms-agent-dotnet/frontend-tools
// and .../generative-ui/tool-based, "agent/ChartAgent.cs". Both pages print the
// same two fragments, used verbatim below.
//
// ADDED: the enclosing class and its `_openAiClient` field. The pages print a
// method and a constant with no class around them and never declare
// `_openAiClient`.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

internal sealed class ChartAgentFactory(OpenAIClient _openAiClient) // ADDED
{
    public AIAgent CreateChartAgent()
    {
        return new ChatClientAgent(
            // CHANGED: doc `_openAiClient.GetChatClient("gpt-6-luna").AsIChatClient(),`. As printed, every
            // run with a frontend tool fails: OpenAI 400 "function tools conflict with the default
            // 'reasoning_effort' ... set 'reasoning_effort' to 'none'". The chain below is the one the
            // Quickstart and the other gpt-6-luna pages print (FINDINGS.md, minor note).
            _openAiClient.GetChatClient("gpt-6-luna")
                .AsIChatClient().AsBuilder()
                .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
                    new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
                .Build(),
            name: "ChartAgent",
            instructions: SystemPrompt,
            tools: []);
    }

    private const string SystemPrompt = """
        You are a data visualization assistant.
        When the user asks for a chart, call render_bar_chart with a concise
        title, description, and data array of {label, value} items.
        Keep final chat responses brief.
        """;
}
