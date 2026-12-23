# Microsoft Agent Framework (.NET) + vue harness

<!-- GENERATED from registry.json by 2-shared/qa-kit/registry.py. Do not edit: change the registry entry. -->

Docs QA harness for CopilotKit + Microsoft Agent Framework (.NET) (vue): https://docs.copilotkit.ai/vue/ms-agent-dotnet. One route per doc page, doc code verbatim, one clip per working page. The goal is to find doc defects; fixes that hide one are banned.

## Rules

`.qa/` is the vendored copy of the shared tooling and rules (written by the sync script; never edit it here). Only the core is always loaded; open the pack for the job at hand.

@.qa/rules/CORE.md

- Building or changing a page, probing, findings: [.qa/rules/packs/build.md](.qa/rules/packs/build.md)
- Recorder actions and clips: [.qa/rules/packs/clip.md](.qa/rules/packs/clip.md)
- Doc drift and versions: [.qa/rules/packs/drift.md](.qa/rules/packs/drift.md)

Every clip is watched by a person before it is uploaded. Never review, score or summarise a recorded clip, and never build anything that does.

## This harness

- Ports (never 3000 / 8000):
  - **5280**: frontend (Vite)
  - **8680**: runtime (my-copilot-app/server.agents.ts, one CopilotRuntime per path prefix)
  - **8681**: quickstart agent (backend/AGUIServer, .NET: the main .NET quickstart's Program.cs)
  - **8682**: page agents (backend/PageAgents, .NET): build with agents, shared state, state rendering, tool rendering, HITL, readables, sub-agents
  - **8685**: the Vue quickstart's own server.ts (BuiltInAgent, quickstart route only)
- Keys: `OPENAI_API_KEY`, `CPK_INTELLIGENCE_API_KEY`. Names in `.env.example`; values in gitignored env files locally and GitHub secrets in CI. Never print or commit them.
- Copied from ms-agent-python/vue: the Vue guide pages' code is the same on both doc trees; the agents are .NET (backend/AGUIServer), not Python.
- Status of every page comes from the team doc (2-shared/team-doc/team-testing-doc.docx, Microsoft-agent-framework (.NET) > Guides (Vue) - MS Dotnet); pages it does not cover are N/A until the owner decides.
- The Vue quickstart is the generic BuiltInAgent quickstart (my-copilot-app/server.ts, 8685); every other page runs on server.agents.ts (8680), whose HttpAgents reach the .NET agent (8681) and the page agents (8682).
- OPENAI_API_KEY: backend/.env, exported by start-all.sh for the .NET agent (the doc uses a .NET user secret) and read by the Node servers.
- The doc's ports 5173 / 8200 / 8000 are overridden (Program.cs hardcodes 8000: CHANGED to 8681).
- `vite` dev never type-checks: `vue-tsc` / `vite build` errors are build-only findings.
- Start everything: `bash start-all.sh`. Recorder: `autorecorder/` (`npm run record -- --pages=<id>`, `doctor`); `autorecorder/core/` is generated, never edited here.
- `assignment.json` is the single record per page: status, findings, and for a working page its clip.

## Working from this repo alone

The rules mention files of the pipeline workspace (`registry.json`, `2-shared/qa-kit/sync.sh`, `registry.py`, `3-output/`). Without that workspace:
- Shared tools are in `.qa/`: `python .qa/pages/deliver.py`, `node .qa/tools/drift.mjs`, `npx tsx ../.qa/tools/probe.mts` (from `autorecorder/`).
- Put downloaded CI runs and approved clips in `out/<YYYY-MM-DD>/runs/` and `out/<YYYY-MM-DD>/deliver/` (gitignored), in place of `3-output/<date>/`.
- Ports, CI settings, the rules and `autorecorder/core/` are set in the pipeline workspace: never edit them here; ask the owner.
