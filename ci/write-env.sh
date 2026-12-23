#!/usr/bin/env bash
# CI only: writes this repo's env files from the job's secrets (never logged). Called by the
# generated .github/workflows/daily.yml; this file is the repo-specific part of that workflow.
# CPK_INTELLIGENCE_API_KEY reaches the threads runtime (my-copilot-app/server.chat.ts) as a job env var.
set -eu
[ -n "${OPENAI_API_KEY:-}" ] || echo "::warning::secret OPENAI_API_KEY is not set; the doc agents will fail"
# backend/.env holds OPENAI_API_KEY: start-all.sh exports it for the .NET agent (doc: a .NET user secret) and the Node servers read it.
printf 'OPENAI_API_KEY=%s\n' "$OPENAI_API_KEY" > backend/.env
