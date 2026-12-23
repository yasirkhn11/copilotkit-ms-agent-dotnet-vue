// HARNESS: the guide pages' .NET agents, one AG-UI server.
//
// The Quickstart (backend/AGUIServer, 8661) maps one agent at "/". The guide
// pages each print their own agent (or none), so this server maps one path per
// page and listens on the three ports the frontend's agent groups use:
//   8662  group A: chat UI pages, frontend tools, app context, threads, voice
//   8663  group B: generative UI pages
//   8664  group C: shared state, human in the loop, interrupts, sub-agents
// (the Vue and Angular harnesses run this same project on one port each: PAGE_AGENT_PORTS)
// Paths do not collide between groups, so every path answers on every port.
// What each page's file holds (verbatim doc code, ADDED lines, stand-ins) is
// said at the top of that file in Pages/.

using System.Text.Json;
using AGUI.Abstractions;
using AGUI.Server;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddAGUIServer();
// Shared State page (verbatim): turn the wrapper's JSON DataContent into a STATE_SNAPSHOT event
builder.Services.Configure<AGUIStreamOptions>(options => options.MapContent(content =>
{
    if (content is not DataContent { MediaType: "application/json" } data) return null;
    try
    {
        using var document = JsonDocument.Parse(data.Data);
        return [new StateSnapshotEvent { Snapshot = document.RootElement.Clone() }];
    }
    catch (JsonException)
    {
        return null;
    }
}));
var app = builder.Build();

string openAiApiKey = builder.Configuration["OPENAI_API_KEY"]
    ?? throw new InvalidOperationException("Set OPENAI_API_KEY");
var openAI = new OpenAIClient(openAiApiKey);
var jsonOptions = app.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();

// HARNESS: a GET on a mapped path answers 405 (AG-UI is POST-only); /health is for start-all.sh and CI.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

// ---- group A (8662) ---------------------------------------------------------
AIAgent quickstart = QuickstartAgent.Create(openAiApiKey);
foreach (var path in new[] {
    "agentic_chat", "prebuilt-sidebar", "prebuilt-popup", "chat-controls", "chat-customization-css",
    "chat-slots", "markdown", "headless-simple", "headless-complete", "multimodal-demo", "voice",
    "threads", "inspector", "programmatic_control", "governed-actions",
    "reasoning-default", "reasoning-custom", // the Reasoning page prints no .NET agent
})
{
    app.MapAGUIServer($"/{path}", quickstart);
}
app.MapAGUIServer("/frontend_tools", new ChartAgentFactory(openAI).CreateChartAgent());
app.MapAGUIServer("/agent-app-context", ContextAgent.Create(openAiApiKey));

// ---- group B (8663) ---------------------------------------------------------
app.MapAGUIServer("/tool-based", new ChartAgentFactory(openAI).CreateChartAgent());
app.MapAGUIServer("/tool-rendering", ToolRenderingAgent.Create(openAI));
app.MapAGUIServer("/a2ui_fixed_schema", new A2uiFixedSchemaAgent(builder.Configuration, loggerFactory, jsonOptions).Create());
app.MapAGUIServer("/declarative_gen_ui", StandInAgents.Create(openAI, "declarative_gen_ui_agent", StandInAgents.A2UI_DYNAMIC_PROMPT));
app.MapAGUIServer("/open-gen-ui", StandInAgents.Create(openAI, "open_gen_ui_agent", StandInAgents.OPEN_GEN_UI_PROMPT));
app.MapAGUIServer("/open-gen-ui-advanced", StandInAgents.Create(openAI, "open_gen_ui_advanced_agent", StandInAgents.OPEN_GEN_UI_ADVANCED_PROMPT));
app.MapAGUIServer("/mcp-apps", StandInAgents.Create(openAI, "mcp_apps_agent", StandInAgents.MCP_APPS_PROMPT));
app.MapAGUIServer("/declarative_json_render", StandInAgents.Create(openAI, "byoc_json_render", StandInAgents.BYOC_JSON_RENDER_PROMPT));
app.MapAGUIServer("/declarative_hashbrown", StandInAgents.Create(openAI, "hashbrown_dashboard", StandInAgents.BYOC_HASHBROWN_PROMPT));

// ---- group C (8664) ---------------------------------------------------------
app.MapAGUIServer("/shared-state", SharedStateStreamingAgent.Create(openAiApiKey, jsonOptions));
var (stepAgent, stepStreamOptions) = StepProgressAgent.Create(openAiApiKey);
app.MapAGUIServer("/shared-state-streaming", stepAgent).WithMetadata(stepStreamOptions);
app.MapAGUIServer("/agent-readonly", ContextAgent.Create(openAiApiKey));
app.MapAGUIServer("/human-in-the-loop", HitlAgent.Create(openAiApiKey));
var interrupt = new InterruptAgentFactory(openAI, jsonOptions, loggerFactory).CreateInterruptAgent();
app.MapAGUIServer("/gen-ui-interrupt", interrupt);
app.MapAGUIServer("/interrupt-headless", interrupt);
// HARNESS STAND-IN: the Sub-Agents page's SubagentsAgent.cs is written against an
// older Microsoft.Agents.AI (AgentThread, AgentRunResponse) and does not compile on
// the version the Quickstart installs; the Quickstart agent answers at the path instead.
app.MapAGUIServer("/subagents", quickstart);

// ---- Vue / Angular route names (the same pages under the paths their runtimes call) ----
app.MapAGUIServer("/build-with-agents", quickstart);          // Build with agents: no .NET agent on the page
app.MapAGUIServer("/state-rendering", StepProgressAgent.Create(openAiApiKey).Agent)
    .WithMetadata(StepProgressAgent.Create(openAiApiKey).StreamOptions); // Vue State Rendering prints the state-streaming Program.cs
app.MapAGUIServer("/hitl", HitlAgent.Create(openAiApiKey));
app.MapAGUIServer("/readables", ContextAgent.Create(openAiApiKey));

// HARNESS: ports from PAGE_AGENT_PORTS (comma list; React 8662,8663,8664, Vue 8682, Angular 8813).
// Set here, not only in Properties/launchSettings.json, so every launch binds the same ones.
app.Urls.Clear();
foreach (var port in (builder.Configuration["PAGE_AGENT_PORTS"] ?? "8662,8663,8664").Split(','))
    app.Urls.Add($"http://localhost:{port.Trim()}");
await app.RunAsync();
