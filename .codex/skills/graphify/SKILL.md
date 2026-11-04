---
name: graphify
description: "For structural code questions in this repository when graphify-out/graph.json exists. Query its local Graphify graph first, then verify every relied-on fact in source."
---

# Graphify — Archestro Meeting Vault pilot

This is a project-scoped, code-only navigation skill. The local graph is ignored at `graphify-out/graph.json`; it is not source authority.

## Query flow (Windows Codex)

For a code relationship question, query the existing graph once using the installed executable directly through Codex's MXC wrapper. Do not use `uv`, install packages, rebuild the graph, use MCP or Cloud, or change sandbox policy.

From PowerShell at the repository root, run a bounded query:

```powershell
codex.exe -c windows.sandbox=mxc sandbox --include-managed-config --permission-profile :workspace -- "$env:USERPROFILE\.local\bin\graphify.exe" query "<focused structural question>" --depth 1 --budget 800
```

Capture the actual exit code, stdout, and stderr. Use graph information only when exit code is zero and useful stdout is returned to the agent. In the verified fresh Codex session, the wrapper failed with `Could not find home directory` both before and after a process-scoped `HOME=$env:USERPROFILE` correction. Do not retry that wrapper or add further environment workarounds in this pilot; use targeted `rg` plus source reads when the error occurs.

Use returned node paths/lines to locate likely code, then inspect the original source before answering. Treat graph edges as navigation hints; they do not prove runtime behavior or correctness. Do not stage or publish anything under `graphify-out/`.

After project code changes, update the graph only when authorized and when an approved Graphify runtime is available. Otherwise mark it stale and use source search. Never rebuild it as part of an unrelated question.
