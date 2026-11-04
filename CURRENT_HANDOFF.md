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
