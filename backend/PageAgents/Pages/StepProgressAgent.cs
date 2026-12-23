// State Streaming: docs.copilotkit.ai/ms-agent-dotnet/shared-state/state-streaming (Program.cs).
// The agent, the step_progress tool and the AGUIStreamOptions mapping are verbatim.
// HARNESS: lifted into a factory; Program.cs maps it at /shared-state-streaming
// with `.WithMetadata(streamOptions)`, as the page does at "/".

using System.ComponentModel;
using System.Text.Json;
using AGUI.Abstractions;
using AGUI.Server;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

internal static class StepProgressAgent
{
    // Define a tool the LLM may call to report its progress
    [Description("Report current step progress.")]
    static string StepProgress([Description("Steps completed so far")] string[] steps)
        => "Progress received.";

    public static (AIAgent Agent, AGUIStreamOptions StreamOptions) Create(string openAiApiKey)
    {
        AITool stepProgress = AIFunctionFactory.Create(StepProgress, name: "step_progress");
        var agent = new OpenAIClient(openAiApiKey)
            .GetChatClient("gpt-6-luna")
            .AsIChatClient().AsBuilder()
            .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
                new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
            .Build()
            .AsAIAgent(
                name: "AGUIAssistant",
                instructions: "You are a helpful assistant that may call the 'step_progress' tool to report intermediate steps.",
                tools: [stepProgress]);

        // Map the completed tool arguments to a shared-state snapshot
        AGUIStreamOptions streamOptions = new AGUIStreamOptions()
            .MapCall("step_progress", call =>
            {
                if (call.Arguments?.TryGetValue("steps", out object? steps) is not true)
                {
                    return [];
                }

                JsonElement snapshot = JsonSerializer.SerializeToElement(
                    new { observed_steps = steps });
                return [new StateSnapshotEvent { Snapshot = snapshot }];
            });

        return (agent, streamOptions);
    }
}
