// Agent Readonly / Agent App Context:
//   docs.copilotkit.ai/ms-agent-dotnet/shared-state/agent-readonly (Program.cs)
//   docs.copilotkit.ai/ms-agent-dotnet/agent-app-context (Program.cs)
// Both pages print the same agent and InjectContextMiddleware, verbatim below.
// HARNESS: lifted out of top-level Program.cs into a factory, so the agent can
// be mapped at /agent-readonly and /agent-app-context instead of "/".

using System.Runtime.CompilerServices;
using System.Text;
using AGUI.Abstractions;
using AGUI.Server;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using AIChatMessage = Microsoft.Extensions.AI.ChatMessage;

internal static class ContextAgent
{
    public static AIAgent Create(string openAiApiKey)
    {
        // Create the base agent
        AIAgent baseAgent = new OpenAIClient(openAiApiKey)
            .GetChatClient("gpt-6-luna")
            .AsIChatClient().AsBuilder()
            .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
                new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
            .Build()
            .AsAIAgent(
                name: "AGUIAssistant",
                instructions: "You are a helpful assistant. Use the provided context about colleagues to answer questions.");

        // Wrap the agent with middleware to inject context
        AIAgent agent = baseAgent
            .AsBuilder()
            .Use(runFunc: null, runStreamingFunc: InjectContextMiddleware)
            .Build();
        return agent;
    }

    // Middleware to inject useAgentContext context as a system message
    static async IAsyncEnumerable<AgentResponseUpdate> InjectContextMiddleware(
        IEnumerable<AIChatMessage> messages,
        AgentSession? session,
        AgentRunOptions? options,
        AIAgent innerAgent,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        // Recover the AG-UI request and inject its context if present
        if (options is ChatClientAgentRunOptions { ChatOptions: { } chatOptions } &&
            chatOptions.TryGetRunAgentInput(out RunAgentInput? input) &&
            input?.Context is { Count: > 0 } context)
        {
            var contextBuilder = new StringBuilder();
            contextBuilder.AppendLine("The following context from the user's application is available:");
            foreach (AGUIContext item in context)
            {
                contextBuilder.AppendLine($"- {item.Description}: {item.Value}");
            }

            var contextMessage = new AIChatMessage(
                ChatRole.System,
                [new TextContent(contextBuilder.ToString())]);

            messages = messages.Append(contextMessage);
        }

        await foreach (var update in innerAgent.RunStreamingAsync(messages, session, options, cancellationToken))
        {
            yield return update;
        }
    }
}
