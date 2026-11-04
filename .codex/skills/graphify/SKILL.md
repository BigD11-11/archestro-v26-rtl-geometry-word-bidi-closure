---
name: graphify
description: "For structural code questions in Archestro Meeting Vault when its local Graphify MCP tool is available. Query the local graph, then verify relied-on facts in source."
---

# Graphify — Archestro Meeting Vault pilot

This project has an ignored, local-only code graph at `graphify-out/graph.json`. It contains structural code relationships and is not source authority.

## Query

For a structural question, first check whether the current session exposes `graphify_local.query_graph`. If available, call it once with a narrow question, use the returned node/file hints, and read the original source before answering. The project MCP server is configured in trusted `.codex/config.toml` on the pilot host and starts the installed local `graphify-mcp.exe` against the existing graph. It allows only read-oriented graph navigation tools.

Do not invoke a nested `codex.exe sandbox` or `codex exec` to run Graphify. That path failed with the documented Windows AppContainer `Could not find home directory` issue. Do not use Graphify Cloud or MCP network transport, `uv tool run`, or rebuild the graph as part of navigation.

If `graphify_local.query_graph` is missing, fails, or returns no useful result, stop Graphify attempts for that task and use targeted `rg` plus direct source reads. Treat edges as navigation hints, not proof of runtime behavior. Never stage, commit, or upload anything from `graphify-out/`.

After source changes, use the graph only if its freshness is independently confirmed. If it is stale and no approved extraction route is available, mark it stale and use source search.
