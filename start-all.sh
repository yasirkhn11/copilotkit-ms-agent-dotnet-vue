#!/usr/bin/env bash
# HARNESS: starts Microsoft Agent Framework (.NET) + Vue on its harness ports (QA-RULES §4: never 3000/8000).
#   8681 quickstart agent (backend/AGUIServer: the main .NET quickstart's Program.cs; the Vue quickstart shows none)
#   8682 page agents (backend/PageAgents, .NET; HARNESS)
#   8680 runtime (my-copilot-app/server.agents.ts; doc: 8200), one CopilotRuntime per path prefix
#   8685 the Vue quickstart's own server.ts (BuiltInAgent; doc: 8200), used by the quickstart route only
#   5280 Vite (doc: 5173)
# Keys: backend/.env (OPENAI_API_KEY; also exported here so the .NET agent reads it, as an alternative to the
# doc's `dotnet user-secrets set`), my-copilot-app/.env.intelligence (CPK_INTELLIGENCE_API_KEY, threads pages).
cd "$(dirname "$0")"
mkdir -p logs
if [ -f backend/.env ]; then set -a; . backend/.env; set +a; fi
(cd backend/AGUIServer && dotnet run > ../../logs/backend-8681.log 2>&1) &
(cd backend/PageAgents && PAGE_AGENT_PORTS=8682 dotnet run > ../../logs/page-agents-8682.log 2>&1) &
cd my-copilot-app
(PORT=8680 npx tsx server.agents.ts > ../logs/runtime-8680.log 2>&1) &
(PORT=8685 npx tsx server.ts > ../logs/runtime-8685.log 2>&1) &
(npm run dev > ../logs/vite-5280.log 2>&1) &
wait
