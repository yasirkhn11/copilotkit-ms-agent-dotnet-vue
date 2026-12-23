// Shared State (read / write): docs.copilotkit.ai/ms-agent-dotnet/shared-state
//
// The page prints (1) the MapContent registration (verbatim in Program.cs) and
// (2) a `StateStreamingAgent : DelegatingAIAgent` excerpt whose middle is
// `// ... run the inner agent and build the new state snapshot`.
//
// The state-recovery block and the DataContent emit below are the excerpt's
// lines verbatim. HARNESS-AUTHORED (the elided middle): the recovered state is
// handed to the model as a system message, the inner agent's updates are
// streamed, and the state is echoed back as the snapshot. The page does not
// say what goes there; a reader has to invent it (FINDINGS.md).
//
// Named SharedStateStreamingAgent: DocGapShims.cs already declares the
// `SharedStateAgent` that the useInterrupt page calls.

using System.Runtime.CompilerServices;
using System.Text.Json;
using AGUI.Abstractions;
using AGUI.Server;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using AIChatMessage = Microsoft.Extensions.AI.ChatMessage;

internal sealed class SharedStateStreamingAgent : DelegatingAIAgent
{
    private readonly JsonSerializerOptions _jsonSerializerOptions; // ADDED

    public SharedStateStreamingAgent(AIAgent innerAgent, JsonSerializerOptions jsonSerializerOptions) // ADDED
        : base(innerAgent) => _jsonSerializerOptions = jsonSerializerOptions;

    public static AIAgent Create(string openAiApiKey, JsonSerializerOptions jsonSerializerOptions) => // HARNESS: the Quickstart agent, wrapped
        new SharedStateStreamingAgent(QuickstartAgent.Create(openAiApiKey), jsonSerializerOptions);

    protected override Task<AgentResponse> RunCoreAsync( // ADDED
        IEnumerable<AIChatMessage> messages, AgentSession? session = null,
        AgentRunOptions? options = null, CancellationToken cancellationToken = default) =>
        RunCoreStreamingAsync(messages, session, options, cancellationToken).ToAgentResponseAsync(cancellationToken);

    protected override async IAsyncEnumerable<AgentResponseUpdate> RunCoreStreamingAsync(
        IEnumerable<AIChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Recover the state sent in the AG-UI request
        JsonElement? currentState = null;
        if (options is ChatClientAgentRunOptions { ChatOptions: { } chatOptions } &&
            chatOptions.TryGetRunAgentInput(out RunAgentInput? input) &&
            input?.State is { ValueKind: JsonValueKind.Object } state)
        {
            currentState = state;
        }

        // HARNESS-AUTHORED: the page's "// ... run the inner agent and build the new state snapshot"
        var stateMessage = new AIChatMessage(ChatRole.System,
            $"Current shared state (written by the user's app): {currentState?.GetRawText() ?? "{}"}");
        await foreach (var update in InnerAgent.RunStreamingAsync(messages.Append(stateMessage), session, options, cancellationToken))
        {
            yield return update;
        }
        if (currentState is not { } parsedStateSnapshot) yield break;

        byte[] stateBytes = JsonSerializer.SerializeToUtf8Bytes(
            parsedStateSnapshot,
            this._jsonSerializerOptions.GetTypeInfo(typeof(JsonElement)));

        // Emit state snapshot as DataContent
        yield return new AgentResponseUpdate
        {
            Contents = [new DataContent(stateBytes, "application/json")]
        };
    }
}
