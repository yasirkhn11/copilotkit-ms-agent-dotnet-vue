// HARNESS: the Vue quickstart (/vue/ms-agent-dotnet/quickstart) shows no .NET agent code, so this harness uses the main
// Microsoft Agent Framework (.NET) quickstart's Program.cs, the same one the React harness runs.
// Doc: https://docs.copilotkit.ai/ms-agent-dotnet/quickstart ("Use an existing agent", .NET tab, step 2 "Program.cs"), verbatim.
// Only change: the port on the last line (QA-RULES §4: never 8000).
#pragma warning disable OPENAI001
using Microsoft.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using OpenAI;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAGUIServer();
var app = builder.Build();

var openAiApiKey = builder.Configuration["OPENAI_API_KEY"]
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY");
var openAI = new OpenAIClient(openAiApiKey);

var agent = openAI.GetChatClient("gpt-6-luna")
    .AsIChatClient().AsBuilder()
    .ConfigureOptions(options => options.RawRepresentationFactory = _ =>
        new OpenAI.Chat.ChatCompletionOptions { ReasoningEffortLevel = new("none") })
    .Build().AsAIAgent(
        name: "MyAgent",
        instructions: "You are a helpful assistant.");

app.MapAGUIServer("/", agent);
app.Run("http://localhost:8681"); // CHANGED: doc http://localhost:8000 (QA-RULES §4: never 8000)
