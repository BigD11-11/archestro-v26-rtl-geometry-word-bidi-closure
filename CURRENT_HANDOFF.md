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

## MCP and direct CLI recovery with matched efficiency probe (2026-11-05)

- **MCP root cause:** the first fresh `codex exec` call was denied because its effective `approval_policy` was `never` and the Graphify tool had no scoped auto-approval. The project config now enables only `query_graph` and sets that server's `default_tools_approval_mode='approve'`; the global approval policy and sandbox were not changed.
- The server did not appear in cold fresh sessions because the default optional MCP startup grace is 1,000 ms, while local Graphify MCP initialization measured ~5.46 sec. Official Codex code omits a still-pending optional MCP from that turn's tool catalog. A one-session `-c mcp_optional_startup_grace_ms=0` probe exposed and invoked `graphify_local.query_graph`; persistent project config now uses `mcp_optional_startup_grace_ms=8000`, and the next independent session invoked it successfully. MCP result identified `MeetingReportWordExporter.SplitByScript` and `SelfTestService.VerifyWordRtlFixture`; source confirms `CreateParagraph` calls `SplitByScript` at exporter line 327 and the fixture exports the Arabic report at `SelfTestService.cs:1212`. Graph hash stayed `A0699047E3DF028E6F051BD9036B472663A62D82FB5A14A3D000F944B3AC273A`.
- The installed direct CLI was separately verified by an independent Codex subagent with exit 0 and stdout visible to the agent, using `graphify.exe query` directly without `uv` or nested Codex. Source verified the same relationship. MCP is the normal route; direct CLI is the fallback.
- Three ephemeral A/B pairs used source SHA `b5b19cde403b70a1848467b03d4f6172ebf709ef`, Codex CLI `0.166.0-alpha.5.1`, model `gpt-6-luna` / low effort, read-only sandbox, and matched task wording. A used source search; B used a bounded Graphify query plus source verification:

| Task | A input/output/total | B input/output/total | A/B wall sec | A/B tool calls | source path activity A/B* | correctness |
|---|---:|---:|---:|---:|---:|---|
| Word RTL fixture → mixed-script split | 86,216 / 652 / 86,868 | 121,911 / 804 / 122,715 | 28.4 / 36.7 | 3 / 4 | 7 / 2 | pass / pass |
| Language mismatch → DOCX rejection | 124,626 / 1,016 / 125,642 | 159,437 / 1,317 / 160,754 | 37.6 / 47.6 | 4 / 4 | 10 / 3 | pass / pass |
| RTL at section, paragraph/run, table | 150,972 / 1,714 / 152,686 | 78,083 / 597 / 78,680 | 49.6 / 26.7 | 5 / 2 | 18 / 1 | pass / pass |
| **Aggregate** | **361,814 / 3,382 / 365,196** | **359,431 / 2,718 / 362,149** | **115.6 / 111.0** | **12 / 10** | **35 / 6** | **all pass** |

- Aggregate observed total-token reduction is `0.83%` (input `0.66%`; output `19.64%`), but task totals vary from Graphify using 41.3% more tokens and 28.0% more tokens to 48.5% fewer tokens. With one observation per task and this variance, token efficiency is not consistent or decision-grade; Graphify stays **optional** for the pilot only. Graphify returns correct navigation results, but it does not justify default use or cross-repo rollout.
- `source path activity` is the distinct `.cs` paths surfaced in source-search/read command outputs; A includes `rg` hits, not strictly OS file-open counts. Treat it as a proxy, not exact file reads. Wall time includes Codex startup.
- Project `.codex/config.toml` is intentionally local/ignored because it contains absolute host paths; only the query tool is enabled. No graph, source code, customer or Golden data was changed or uploaded.

## Competitive local code-tool review — pre-execution snapshot (superseded below)

- Preflight refs: pilot branch `codex/graphify-oss-pilot-20261104`, HEAD `b79ee22a00a6c5c42f904b910d462a5b8dda6e02`; benchmark source SHA `b5b19cde403b70a1848467b03d4f6172ebf709ef`; existing local Graphify code graph SHA-256 remains `A0699047E3DF028E6F051BD9036B472663A62D82FB5A14A3D000F944B3AC273A`.
- Host inventory: Graphify and graphify-mcp are already installed in the existing uv tool environment at 0.9.102; CodeGraph, Serena and Repowise are not installed/observed. Python 3.14.6, uv 0.11.29, Node 24.16.0, npm 11.13.0, and Codex CLI 0.160.1 were observed. The prior Graphify benchmark used Codex 0.166.0-alpha.5.1.
- Official source review: the requested `StarQuant/codegraph-mcp` is a fork and has no published releases; its README points to canonical `colbymchenry/codegraph`, whose latest reviewed release is v1.6.2 / MIT and documents Windows and Codex MCP support. Its telemetry is opt-out; `DO_NOT_TRACK=1` also disables update checks. Serena's latest reviewed release is v2.1.0; its app is GPL-3.0-or-later and documents a usage-reporting opt-out. Repowise's local mode was reviewed but no need to add its wider provider/telemetry setup was found. See official sources in the central Application Tool Capability Registry.
- No additional tool was installed or registered, and no graph/index was built or changed. The requested four-method, 12-run comparison is **NOT RUN** because this host lacks a supported independent fresh Codex session path for exposing new MCP tools and matched telemetry; the previously observed nested Windows Sandbox route returns `Could not find home directory`. Repeating it would violate the no-repeat constraint. No claim of competitor accuracy or savings is made.
- Pilot decision remains unchanged: Graphify MCP/direct CLI are proven and optional in this pilot only; previous matched Graphify measurement showed 0.83% apparent aggregate token reduction with high per-task variance; source search remains default. No product source, Golden state, owner data or graph was changed.

## Competitive local code-tool execution (2026-11-05)

- **Preflight/source:** pilot branch `codex/graphify-oss-pilot-20261104`, starting HEAD `0c6595ea6db5c6efb9bb11287871f4cbb81e0bf0`; `source/` tree SHA `fff43f33fdc558b8a6609f50315bbd4c9c33d615`; existing local Graphify graph SHA-256 `A0699047E3DF028E6F051BD9036B472663A62D82FB5A14A3D000F944B3AC273A`.
- **Matched environment:** 12 fresh ephemeral standalone Codex sessions, all on CLI `0.166.0-alpha.5.1`, `gpt-6-luna`, low reasoning, read-only sandbox, same source SHA and one narrow architecture question per task. A = source search; B = existing Graphify MCP; C = isolated CodeGraph MCP; D = isolated Serena MCP. No nested Codex inside AppContainer, Administrator, Cloud, global Codex config edit, or persistent CodeGraph/Serena MCP registration.
- CodeGraph `@colbymchenry/codegraph` 1.6.2 (MIT) was installed only under ignored local pilot tooling, with `DO_NOT_TRACK=1` and `CODEGRAPH_NO_DOWNLOAD=1`; its separate local index covered 65 code files (1,886 nodes / 4,772 edges; build ~13.68 s). Serena `serena-agent` 2.1.0 (GPL-3.0-or-later) was installed in a separate workspace-local tool directory with `SERENA_USAGE_REPORTING=false`. No Serena code was merged. Graphify remained installed at 0.9.102; its graph was not rebuilt.
- Per-task token telemetry is `input / cached input / output / total`; cached input is included in input.

| Task / method | Input / cached / output / total | Wall seconds | Tool events | Accuracy |
|---|---:|---:|---:|---|
| T1 Source Search | 126,197 / 93,952 / 836 / 127,033 | ~34.9 | exact count not retained | PASS |
| T1 Graphify | 101,164 / 88,960 / 702 / 101,866 | 28.75 | 2 graph queries | PASS |
| T1 CodeGraph | 91,484 / 69,376 / 1,087 / 92,571 | ~25 | 2 graph queries | PASS |
| T1 Serena | 399,541 / 361,600 / 1,590 / 401,131 | ~62 | multiple; exact count not retained | PASS |
| T2 Source Search | 80,974 / 64,256 / 870 / 81,844 | 35.57 | 3 | PASS |
| T2 Graphify | 185,530 / 163,328 / 1,438 / 186,968 | 59.48 | 6 | PASS |
| T2 CodeGraph | 166,923 / 137,472 / 810 / 167,733 | 33.20 | 4 | PARTIAL: omitted the exact DOCX assertions requested |
| T2 Serena | 156,224 / 129,152 / 743 / 156,967 | 38.31 | 5 | PASS |
| T3 Source Search | 97,680 / 73,216 / 881 / 98,561 | 34.32 | 3 | PASS |
| T3 Graphify | 134,216 / 116,096 / 1,019 / 135,235 | 43.93 | 4 | PASS |
| T3 CodeGraph | 165,002 / 137,984 / 733 / 165,735 | 33.12 | 4 | PASS |
| T3 Serena | 124,689 / 112,768 / 546 / 125,235 | 27.38 | 5 | PASS |

- Totals across the three samples: Source Search **307,438**; Graphify **424,069**; CodeGraph **426,039**; Serena **683,333**. Relative to Source Search, observed total tokens were Graphify **+37.9%**, CodeGraph **+38.6%**, Serena **+122.3%**. This is a 3-task pilot, not a universal estimate. There are no reliable OS-level file-open counts; JSON command/MCP event counts are not file-read counts.
- Startup/index cost: Graphify startup was previously measured at ~5.46 s; its existing graph build cost was sunk. CodeGraph's separate local index build took ~13.68 s. Serena MCP startup/indexing was not separated from Codex wall time. All wall times include Codex startup; T1 wall time and source/Serena T1 tool-event counts are approximate/not reconstructed from a saved event receipt.
- On the two Stopwatch-recorded tasks T2/T3, mean wall time was Source Search 34.94 s, Graphify 51.71 s (+48.0%), CodeGraph 33.16 s (-5.1%), Serena 32.84 s (-6.0%). The CodeGraph 13.68 s one-time index build adds ~4.56 s/task if amortized across these three tasks, erasing its small apparent query-time lead; Serena indexing/startup was not separately measured. This small sample does not establish a general time advantage.
- **Decision:** direct Source Search remains default. Keep Graphify optional for structural multi-hop questions when the graph is current; no consistent token/time benefit was shown, and cross-project rollout is not justified. CodeGraph and Serena remain evaluation-only, not adopted project integrations. No product source, customer, Golden, or released files were changed.
