# Current handoff — V30 customer release

The V30 / Customer 1.2.0 implementation, clean package, owner upgrade, and QA are complete on branch `codex/v30-full-closeout`.

- Product source commit: `17f159d627df18c38b60f83cdf79d0a8b17f34d9`.
- Final report and sanitized evidence: `DELIVERY/V1_2_0_FINAL/`.
- Customer offline package SHA-256: `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`.
- Owner install is running from the installed executable after Desktop shortcut launch. Data was preserved.
- No further migration or package rewrite is authorized by this handoff. Future work should start from the release branch and follow `VERSION.md`.

See the acceptance limits in the final report before claiming live cloud or physical Drive validation.

## Developer navigation pilot (separate, non-product branch)

An isolated branch `codex/graphify-oss-pilot-20261104` was created from the V30 delivery commit `12b5269173a70f56057bb1095e8817f98b6bee57`. Graphify OSS 0.9.102 built a local-only code graph from `source/` (76 code files; 1,986 nodes; 4,868 edges; code-only, no clustering). The ignored graph output is not part of Git. Product source and customer data were not changed.

Project `AGENTS.md` documents source-first navigation and optional Graphify. Closure attempt on 2026-11-04 created a temporary Python venv inside ignored `graphify-out/`, then a fresh Codex `workspace-write` session received `Access is denied` when starting that workspace-local Python executable. Per owner instruction, no Graphify install/query or further workaround was attempted. The temporary venv was retained locally and is ignored by Git; the existing graph was not rebuilt or changed. Graphify integration is **DEFERRED**; Codex should use direct source search by default. Do not treat this pilot as a released product change.

## Targeted Codex MXC Graphify recovery (2026-11-04)

- Source checkout: `source/` at SHA `b5b19cde403b70a1848467b03d4f6172ebf709ef`. Existing graph unchanged at SHA-256 `A0699047E3DF028E6F051BD9036B472663A62D82FB5A14A3D000F944B3AC273A` (1,986 nodes).
- Codex packaged CLI `0.166.0-alpha.5.1` with per-command `windows.sandbox=mxc` successfully launched Windows Python 3.14.6. A direct installed `graphify.exe query` via Codex MXC sandbox returned graph results without changing/rebuilding the graph. Source readback confirmed the relevant Word RTL files/methods (`MeetingReportWordExporter.SplitByScript` and `SelfTestService.VerifyWordRtlFixture`).
- Fresh Codex agent route using `uv tool run --from graphifyy==0.9.102` failed because the MXC container could not write uv's sandbox-local interpreter cache. A separate agent run invoked the installed executable directly but exposed no graph result to the agent; do not claim agent-level graph use based on this. `AGENTS.md` now records the direct executable route as a bounded trial and requires visible output, then source verification.
- A source-only Codex session used 116,257 input / 835 output tokens. The Graphify-agent attempt that failed at uv used 156,834 input / 987 output; a direct-executable agent attempt used 124,721 input / 925 output but returned no visible graph output. These are not a valid matched Graphify-vs-source benchmark; token savings remain `NOT_MEASURABLE`.
- No Docker or Cloud path was evaluated because MXC successfully ran Python and the Graphify CLI itself succeeded through the direct Codex sandbox route. No packages, Windows settings, or product files were changed. Pilot remains isolated; no rollout.

## Final bounded Codex agent and MCP check (2026-11-04)

- From the active Codex agent session, the installed `graphify.exe` was invoked through the packaged Codex CLI's per-command MXC sandbox wrapper (`windows.sandbox=mxc`, workspace permission). Exit code was 0, Graphify stdout reached the agent, and stderr was empty. The bounded query returned `MeetingReportWordExporter.SplitByScript()` at `Services/MeetingReportWordExporter.cs:407` and `SelfTestService.VerifyWordRtlFixture()` at `Services/SelfTestService.cs:1192`. Source inspection confirmed the exporter invokes script splitting and sets RTL text direction; the fixture exports and checks a mixed Arabic/English DOCX. Graph and source SHAs remain unchanged.
- This proves use in the current active agent process, not discovery by a fresh Codex session. Fresh nested agent invocation did not expose graph output. The isolated project MCP configuration also failed to surface Graphify tools after the official optional MCP dependencies were made available locally. The temporary `.codex/config.toml` and launcher were removed; no global Codex config was changed. An ignored optional dependency bundle remains under `graphify-out/.codex-mcp-deps` locally and is not staged or published.
- A1 source-only run: 64,348 input / 432 output / 64,780 total tokens, 19.53 s, 2 command calls, 2 source files. B1 Graphify-agent run failed to expose graph output: 205,320 input / 1,316 output / 206,636 total tokens, 62.07 s, 8 calls, 5 source files. These runs are not a valid successful matched comparison; `TOKENS_NOT_MEASURABLE`. Accuracy for the active-session graph relationship/source check passed; no benchmark or rollout decision can be inferred from it.
- Graphify remains optional for this isolated pilot; source search remains the fallback, token savings are unproven, and no product, customer, Golden, or released state was modified.

## Fresh-session skill discovery closure (2026-11-05)

- The repo-scoped skill at `.codex/skills/graphify/SKILL.md` was shortened to a project-only query workflow. A new independent `codex exec` session selected the skill and read its instructions.
- Its one MXC-wrapped direct Graphify query returned exit code 1, no useful stdout, and stderr `Could not find home directory`. The single bounded correction set `HOME` to `USERPROFILE` for that child process only; the fresh-session query still returned exit 1 and the same error. No settings or sandbox policy changed. Per instruction, no further Graphify attempts were made.
- The agent fell back to targeted source reads and correctly identified `SelfTestService.VerifyWordRtlFixture` at `Services/SelfTestService.cs:1192`, which exports an Arabic report through `MeetingReportWordExporter.Export`; source confirms paragraph creation calls `SplitByScript` at `MeetingReportWordExporter.cs:327`.
- Fresh-session Graphify runtime is **HOLD** despite skill auto-discovery. Token savings are `NOT_MEASURABLE`; no A/B benchmark was run. The first failed fresh session consumed 115,212 input / 707 output tokens while loading the longer skill; the post-correction session consumed 98,629 / 542. Both totals include instructions and source reads and are not Graphify measurements.
- Keep Graphify optional. On this verified fresh-session home-directory error, use direct source search and do not retry the wrapper or add environment workarounds. The existing graph was not rebuilt; product/release files remain untouched.

## Local Graphify MCP recovery (2026-11-05)

- Nested Codex `exec` launched `codex.exe sandbox` and hit `Could not find home directory`, matching OpenAI issue #45871's Windows AppContainer nested-execution failure class. The host's exact internal root is unproven; do not repeat this route.
- Installed the official `graphifyy[mcp]==0.9.102` extra into the existing Graphify uv tool environment after `graphify-mcp.exe` initially failed with `ModuleNotFoundError: mcp`. Local stdio handshake/list succeeded in ~5.46 sec; existing graph SHA-256 remained `A0699047E3DF028E6F051BD9036B472663A62D82FB5A14A3D000F944B3AC273A`. No graph rebuild.
- Trusted project `.codex/config.toml` registration loads. First fresh Codex MCP call was rejected under host `approval_policy=never`. Project config was narrowed to only `query_graph` with per-tool approval; next fresh session did not expose that tool. No global config/security change. The local config remains untracked and excluded in `.git/info/exclude`.
- Fresh agent source fallback verified `SelfTestService.VerifyWordRtlFixture` at `source/Services/SelfTestService.cs:1192` and `MeetingReportWordExporter.CreateParagraph` calling `SplitByScript` at `source/Services/MeetingReportWordExporter.cs:327`; Graphify itself was not queried by that agent.
- Status: local MCP server `PASS`; fresh-agent tool exposure/query `HOLD`; tokens `NOT_MEASURABLE`; pilot remains optional/source-first. No benchmark or rollout.

## Codex MCP visibility follow-up (2026-11-05)

- The project config was narrowed further to one tool (`query_graph`) with server default approval `approve`, as supported by Codex config. In a fresh standalone `codex exec` session, the requested tool still did not appear.
- A temporary, reversible user-level registration for the same single local server/tool was then tried with a backup of `~/.codex/config.toml`. `codex mcp list --json` showed the server enabled, but a second fresh standalone session still reported the tool unavailable. The original user config was restored byte-for-byte and the backup removed. No global settings remain changed.
- Result: server process and MCP handshake can run locally, CLI configuration sees the server, but Codex exec does not expose the tool to its agent. Likely boundary is Codex session/tool injection or the execution host's approval policy; exact internal cause is not exposed in session output. No query was returned and no token comparison is valid. Keep local project config optional, source fallback mandatory, graph unchanged.
