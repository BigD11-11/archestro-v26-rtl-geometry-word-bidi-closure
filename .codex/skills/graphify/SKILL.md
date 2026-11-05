---
name: graphify
description: "For structural code questions in Archestro Meeting Vault. Query the local Graphify MCP or installed CLI when available, then verify relied-on facts in source."
---

# Graphify — Archestro Meeting Vault pilot

This project has an ignored, local-only code graph at `graphify-out/graph.json`. It contains structural code relationships and is not source authority.

## Query

For a structural question, first check whether the current session exposes `graphify_local.query_graph`. If available, call it once with a narrow question, use the returned node/file hints, and read the original source before answering. The trusted project config on the pilot host enables only this read-oriented tool and waits up to 8 seconds for optional MCP startup. If MCP is missing, try the installed direct executable once, provided it is accessible in the current session:

```powershell
& "$env:USERPROFILE\.local\bin\graphify.exe" query "<narrow structural question>" --context call --depth 1 --budget 500
```

Use the stdout only when the exit code is zero and useful graph results reach the agent. This direct route was verified in an independent Codex subagent; it does not use `uv` or start a nested Codex process.

Do not invoke a nested `codex.exe sandbox` or `codex exec` to run Graphify. That path failed with the documented Windows AppContainer `Could not find home directory` issue. Do not use Graphify Cloud or MCP network transport, `uv tool run`, or rebuild the graph as part of navigation.

If both MCP and direct CLI are unavailable, fail, or return no useful result, stop Graphify attempts for that task and use targeted `rg` plus direct source reads. Treat edges as navigation hints, not proof of runtime behavior. Never stage, commit, or upload anything from `graphify-out/`.

After source changes, use the graph only if its freshness is independently confirmed. If it is stale and no approved extraction route is available, mark it stale and use source search.
