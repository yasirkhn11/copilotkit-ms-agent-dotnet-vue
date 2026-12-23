// useInterrupt / headless interrupts: docs.copilotkit.ai/ms-agent-dotnet/human-in-the-loop/useInterrupt,
// "agent/InterruptAgent.cs". The method body is verbatim.
//
// ADDED: the enclosing class and the `_openAiClient`, `_jsonSerializerOptions`
// and `_loggerFactory` fields the method uses; the page declares none of them.
// `AsLunaChatClient()` and `SharedStateAgent` are not defined by any page:
// harness shims in DocGapShims.cs.

using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

internal sealed class InterruptAgentFactory( // ADDED
    OpenAIClient _openAiClient, JsonSerializerOptions _jsonSerializerOptions, ILoggerFactory _loggerFactory)
{
    public AIAgent CreateInterruptAgent()
    {
        var chatClient = _openAiClient.GetChatClient("gpt-6-luna").AsLunaChatClient();

        // No backend fallback tool is registered. If the frontend tool is
        // missing, the demo should fail visibly instead of bypassing the
        // picker with a server-side response.
        var chatClientAgent = new ChatClientAgent(
            chatClient,
            name: "InterruptAgent",
            instructions: @"You are a scheduling assistant. Whenever the user asks you to book a call
or schedule a meeting, you MUST call the `schedule_meeting` tool. Pass a short `topic`
describing the purpose and `attendee` describing who the meeting is with. After the tool
returns, confirm briefly whether the meeting was scheduled and at what time, or that the
user cancelled.",
            tools: []);

        return new SharedStateAgent(chatClientAgent, _jsonSerializerOptions, _loggerFactory.CreateLogger<SharedStateAgent>());
    }
}
