# Current handoff — V30 customer release

## 2026-12-10 — Owner continuation checkpoint (source work; not deployment)

The accepted V30 customer release remains immutable at source commit `17f159d627df18c38b60f83cdf79d0a8b17f34d9` and ZIP SHA-256 `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`. This continuation is on `codex/mv-v30-d-data-root-20261210`, based on the already-accepted D-root source commit `6bc7a460a7a5f686a03a7e8d59abbb356426cafe`; it does not replace the accepted ZIP or claim hash equivalence.

- Recovered lawful native Whisper inputs from official upstreams: whisper.cpp v1.9.2 Windows x64 release asset 8,194,445 B, SHA-256 `49DCC16DE826F20BD53D44F947A1AE49DFA81F86CAD67A64D80820CB192D674A`; model `ggml-large-v3-turbo-q5_0.bin`, 574,041,195 B, SHA-256 `394221709CD5AD1F40C46E6031CA61BCE88931E6E088C188294C6D5A55FFA7E2` at upstream model revision `0b364b566045a405be7225ee1e415a073e04da77`. Both upstream code/model licenses are MIT. Windows Authenticode reports the official executable and DLL as `NotSigned`; pinned hashes and source provenance are recorded, not an Authenticode claim.
- Added compatible `whisper-cli.exe` discovery and invocation while retaining the legacy bridge. V30 production settings now prefer a native engine inside the D app directory rather than a still-valid V25 C engine path; V25 retains its configured path. Release/win-x64 build on Lenovo SDK 10.0.405: 0 errors, 12 existing warnings. Product-level synthetic no-egress integration: PASS; exact synthetic English speech produced TXT/SRT, and transcript text was absent from stdout, stderr and the process log. No actual meeting audio or owner data was read.
- Existing D-root contract acceptance remains 15/15 synthetic checks at commit `6bc7a460a7a5f686a03a7e8d59abbb356426cafe`; not repeated. A separate synthetic four-file V25 install/profile/settings/opaque-protected-state byte restore passed. It does not test actual DPAPI or establish an independent owner profile backup.
- Current Lenovo remains installed V25 on C. C runtime, owner profile/settings/DPAPI and owner data were not read or changed. The D archive is DATA ONLY; the full app/profile/DPAPI rollback remains unproven. The safe rollback design is to leave the current C V25 runtime/profile/data untouched and boot it under the same Windows user if V30 D acceptance fails; no independent C rollback copy was created.
- No accepted V30 ZIP or its per-entry manifest was reconstructed. The accepted V30 Qwen entry hash/provenance is unknown; the existing installed Qwen hash is V25 evidence only. No removable USB was connected, so no physical USB keeper or USB first-run was completed. Arabic native transcription remains untested because no Arabic speech fixture/voice is available.
- QA: `MV-V30-NATIVE-RECOVERY-20261210-01`, one bounded root `D:\ARCHESTRO_QA\MV_V30_NATIVE_RECOVERY_20261210`, ceiling 7 GiB. Build, synthetic Whisper integration and synthetic rollback fixture are the only new tests. Final teardown receipt is recorded in the owning product handoff; no customer or owner-data output is retained.

`CURRENT_PHASE=SOURCE_NATIVE_WHISPER_RECOVERY_COMPLETE__PACKAGE_AND_ROLLBACK_HOLD`; `SOURCE_SHA=6bc7a460a7a5f686a03a7e8d59abbb356426cafe` before this change; `PRODUCT_STATE=V25_INSTALLED_KEEP`; `V30_DEPLOYED=NO`; `BLOCKER=accepted V30 per-entry/Qwen provenance and physical USB absent; full independent V25 app/profile/DPAPI restore unproven`; `NEXT_EXACT_ACTION=obtain the accepted package or exact V30 Qwen manifest/provenance and an authorized USB target, then produce one offline package and run the prescribed synthetic first-run/restore acceptance; do not install or modify owner data`.

The V30 / Customer 1.2.0 implementation, clean package, owner upgrade, and QA are complete on branch `codex/v30-full-closeout`.

- Product source commit: `17f159d627df18c38b60f83cdf79d0a8b17f34d9`.
- Final report and sanitized evidence: `DELIVERY/V1_2_0_FINAL/`.
- Customer offline package SHA-256: `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`.
- Owner install is running from the installed executable after Desktop shortcut launch. Data was preserved.
- No further migration or package rewrite is authorized by this handoff. Future work should start from the release branch and follow `VERSION.md`.

See the acceptance limits in the final report before claiming live cloud or physical Drive validation.
