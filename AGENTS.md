# AGENTS.md

## Product authority

- Accepted CustomerVersion 1.1.0 / V29 is immutable; do not replace or rewrite its package, report, hashes, or release history.
- Active release task: CustomerVersion 1.2.0 / InternalBuild V30, based on the accepted V29 product.
- Aims is out of scope: NO TOUCH.
- WhatsApp Business and Mobile companion are history/future scope only; do not implement them in V30.
- Preserve owner data. Back up DB/WAL/SHM/settings and verify semantic equality before and after owner migration.
- Never place private owner records, credentials, logs, or settings in GitHub evidence or customer packages.

## V30 scope

- System Status Pulse, WASAPI audio health, Drive Desktop folder detection, Archestro Inbox and canonical intake queue.
- Groq Whisper Large V3 Turbo, DeepSeek cloud intelligence, native-whisper and Local Qwen.
- Cloud Fast / Offline / Custom, local/cloud usage and immutable cost accounting, bilingual Arabic/English UX.
- Additive migration, clean offline customer package, clean install, owner upgrade, shortcuts, regression, and Taste Pass.

## Engineering and acceptance

- Keep local Offline mode the clean-install default and guarantee no cloud transfer while it is selected.
- Keep cloud keys DPAPI-protected for the current Windows user; never include secrets in logs, screenshots, commits, or packages.
- File intake watches only the configured folder, uses a stable-file guard and SHA-256 dedupe, and never deletes the source by default.
- Test on Windows with Release build and win-x64 self-contained publish. Run the named regression gates and inspect the final UI in Arabic and English.
- Do not declare release PASS until installation, owner data, shortcuts, clean package, privacy scan, regression, and Taste Pass all have evidence.

## Source navigation and optional Graphify

This repository has a **local-only** code graph at `graphify-out/graph.json`. It was built by Graphify OSS 0.9.102 from `source/` with `--code-only --no-cluster`; it contains AST-derived code relationships only (no docs, customer data, or model-generated semantic extraction). Graphify is optional navigation, not source authority. On the current Windows host, a Codex MXC sandbox command successfully launched Python and queried the existing graph through the installed Graphify executable. A fresh Codex agent's standard `uv tool run` route failed on uv cache access; a separate direct-executable agent session returned no visible graph output. Agent-level integration is not yet proven end to end.

Use Graphify only if the active Codex session can already launch an approved local Graphify runtime and the graph is fresh; then follow **GRAPH-FIRST WHEN VALID / SOURCE-VERIFIED ALWAYS**:

- Prefer `rg` and exact source reads for routine navigation. If the local graph is missing or stale, use source search; do not silently build a graph during an unrelated task.
- On this host, do not use `uv tool run` for Graphify; it attempts to write uv's managed interpreter cache and fails inside Codex. Use `& "$env:USERPROFILE\.local\bin\graphify.exe" query "<specific structural question>" --depth 1 --budget 800` for a focused query, or `path "<symbol or file>" "<symbol or file>"` for a relationship. Keep queries bounded and require visible query output before relying on it. If the installed executable is missing, the query returns no output, or the active sandbox cannot launch it, fall back to targeted source search; do not relocate caches or change sandbox policy.
- Before relying on the graph after a source change, verify that `graphify-out/graph.json` exists and rebuild only when an update is needed and authorized. The previously used command is `& "$env:USERPROFILE\.local\bin\graphify.exe" extract source --code-only --no-cluster --force --out .`; it scans only `source/`, skips images and documents, uses local AST extraction, and makes no semantic/model calls. This extraction command has not been retested inside Codex MXC; if it fails, use source directly and mark the graph stale/unavailable.
- Read the exact cited source files and lines before making a code change. Graph edges marked `INFERRED` are hypotheses until confirmed in source. The graph never proves runtime behavior or test correctness.
- After changing code, run the same code-only extraction command above and sanity-check the affected node/path. If extraction is unavailable, mark the graph stale and rely on source until it is rebuilt.
- `graphify-out/` is ignored and must remain local. Do not stage, commit, push, upload, or otherwise share graph output, caches, reports, or source-derived graph data.
- Use the installed `$graphify` skill when explicitly requested or when its query workflow materially helps; do not run its broad semantic/document pipeline for this code-only pilot. Codex does not require Graphify hooks; do not add the `graphify hook-check` no-op hook.
