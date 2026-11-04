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
