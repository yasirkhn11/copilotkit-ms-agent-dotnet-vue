# Findings: CopilotKit docs, Microsoft Agent Framework (.NET) + Vue

Open doc defects for https://docs.copilotkit.ai/vue/ms-agent-dotnet. Statuses and reasons come from the team testing doc (`team-testing-doc.docx`, "Microsoft-agent-framework (.NET) > Vue (.NET) - QuickStart" and "Guides (Vue) - MS Dotnet"); the harness builds every page verbatim. Pages the team doc does not cover are `N/A` until the owner decides.

Stack: `@copilotkit/vue` / `@copilotkit/runtime` (npm latest in CI), Vite · `Microsoft.Agents.AI.Hosting.AGUI.AspNetCore` 1.19.0-preview.260822.1, `Microsoft.Agents.AI.OpenAI` 1.19.0 · .NET SDK 10.0, Node 26, npm 11 · Microsoft Windows 11 · docs snapshot 2026-12-23.

## Dev blockers

### [Agent Read-Only Context](https://docs.copilotkit.ai/vue/ms-agent-dotnet/shared-state/agent-readonly)

**#2** The agent does not read the context (team doc).

### [Readables](https://docs.copilotkit.ai/vue/ms-agent-dotnet/agent-app-context)

**#3** The page's frontend code is Next.js, not Vue (team doc).

### [Sub-agents](https://docs.copilotkit.ai/vue/ms-agent-dotnet/multi-agent/subagents)

**#4** The page's frontend code is Next.js, not Vue (team doc).

## Minor defects

### [Quickstart](https://docs.copilotkit.ai/vue/ms-agent-dotnet/quickstart)

**#1** The runtime file registers a `BuiltInAgent`; the page shows no .NET agent code (team doc). The harness runs the main .NET quickstart's `Program.cs` for the other pages.

## Backend notes (harness)

- The guide pages' .NET agents run in `backend/PageAgents` (8682), the same project as the React harness; each file in `Pages/` says what is verbatim. Sub-agents: the page's `SubagentsAgent.cs` targets an older Microsoft.Agents.AI (`AgentThread`, `AgentRunResponse`) and does not compile; the Quickstart agent answers at `/subagents`. Shared State: the `StateStreamingAgent` excerpt elides its core; harness-authored middle. Tool Rendering: `agent/Program.cs` cannot be built (`MapAGUI`, undefined factories); harness agent with the page's `get_weather`.
