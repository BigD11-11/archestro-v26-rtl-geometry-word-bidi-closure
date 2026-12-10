# Project status — Archestro Meeting Vault

## 2026-12-10 continuation status

- Accepted release status stays PASS at immutable customer source `17f159d627df18c38b60f83cdf79d0a8b17f34d9` and package SHA `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`.
- Active Lenovo install is V25 on C; V30 remains NOT INSTALLED. The V30-only fail-closed D-root source commit `6bc7a460a7a5f686a03a7e8d59abbb356426cafe` remains accepted for 15/15 synthetic contract checks. No Golden QA was repeated.
- Native Whisper was recovered from official upstream artifacts and integrated through `whisper-cli.exe` compatibility. V30 production selects the D-packaged engine if old V25 settings still contain a C bridge path; V25 path behavior is preserved. Release/win-x64 build: 0 errors, 12 warnings. App-level synthetic no-egress transcription: PASS; TXT/SRT created and transcript text excluded from stdout, stderr and the process log.
- Official whisper.cpp v1.9.2 executable and DLLs are Authenticode `NotSigned`; their publisher asset and model SHA-256 values are pinned in `BUILDER_MANIFEST.md`. Upstream licensing is MIT. This is provenance/integrity evidence, not a digital-signature assertion.
- One synthetic byte-exact restore fixture covering app, settings and an opaque protected-state file passed (4 files). Actual V25 profile, settings and DPAPI were not read or tested. Keep C V25 and its profile/data untouched as rollback authority; D archive remains DATA ONLY.
- The installed V25 Qwen CLI was invoked with a synthetic prompt, but did not exit in expected non-interactive mode; its process was stopped and the component result is `NOT_RUN/INCONCLUSIVE`. Do not repeat until a non-interactive runner is evidenced.
- No customer ZIP was recreated, no USB was connected, no V30 install or owner-data migration occurred. Package first-run, Qwen V30 provenance, Arabic native transcription, actual DPAPI recovery and operational cutover remain NOT_RUN/HOLD.
- `QA_RUN_ID=MV-V30-NATIVE-RECOVERY-20261210-01`; one task-owned QA root; cleanup receipt and zero-leftover check are recorded in the product owner handoff. No owner data was accessed.

**Current release:** 1.2.0 / V30

**Release state:** `ARCHESTRO_MEETING_VAULT_1_2_0_CUSTOMER_RELEASE_PASS`

**Release source commit:** `17f159d627df18c38b60f83cdf79d0a8b17f34d9`

**Customer package SHA-256:** `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`

## Current result

- Windows x64 Release publish and clean offline package verification: PASS.
- Clean package install and Local/Offline first-run defaults: PASS.
- Owner upgrade and both shortcuts: PASS; owner database integrity and foreign keys pass, and business-table semantic hashes match pre-upgrade.
- Local Qwen report and zero-cost ledger QA: PASS; cached reopen did not add ledger entries.
- Arabic/English WPF geometry and DOCX/Word visual checks: PASS.
- Inbox watcher/deduplication, synthetic Google Drive configured-root detection, Groq transport/cost/cancellation guards, and system status signals: PASS in deterministic QA.
- `native-whisper` system QA: PASS on retry. One preceding run failed during transcript finalization; the service did not expose its swallowed exception.

## Acceptance limits recorded

- No live Groq or DeepSeek request was sent because this run had no authorized test credential in the clean QA environment.
- The device exposed no actual Google Drive Desktop root. Synthetic configured-root detection passed; a real synced-folder owner smoke remains unobserved.
- Desktop reported low available storage during visual QA. The package and owner install are valid; the warning is retained as a device condition.
- WhatsApp Business and mobile companion remain history-only and are outside 1.2.0.

See [`DELIVERY/V1_2_0_FINAL/FINAL_CUSTOMER_RELEASE_REPORT.md`](DELIVERY/V1_2_0_FINAL/FINAL_CUSTOMER_RELEASE_REPORT.md) and its QA matrix for evidence and exact artifact hashes.
