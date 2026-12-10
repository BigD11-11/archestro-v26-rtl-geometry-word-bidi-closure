# Archestro Meeting Vault — BUILDER_MANIFEST

Status: **PARTIAL / NEEDS_RECOVERY** (backfilled from documented V30 accepted release; **not** a fresh reproducible build check).  
Updated: 2026-12-09. Owner: MOHAMMED_PERSONAL_PROJECT. No source-code, runtime, build or device mutation.

## Product and accepted source

- Product: **Archestro Meeting Vault**; Windows desktop **.NET 10 / WPF, win-x64, self-contained publish**, offline-first.
- Repository: `BigD11-11/archestro-v26-rtl-geometry-word-bidi-closure`.
- Release branch: `codex/v30-full-closeout`; accepted implementation commit (immutable): `17f159d627df18c38b60f83cdf79d0a8b17f34d9`; final delivery commit: `12b5269173a70f56057bb1095e8817f98b6bee57`.
- Customer Version: `1.2.0`, internal `V30`, acceptance `ARCHESTRO_MEETING_VAULT_1_2_0_CUSTOMER_RELEASE_PASS`.
- Published EXE SHA256 `720F6E4C841F76B772A556A65CED3E3AE2B003D1F18C5E6C66F27517E2E0202B`.
- Final customer 90-entry offline ZIP 3,763,321,163 B, SHA256 `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`. **Not physically located on current Lenovo host in Dec 2 bounded path checks**.
- Remote source ZIP SHA256 `87341CC61D7B99A09384EDA93F35AE77122207029943DF38DFECAE4A5A87C5F0`; Proof ZIP `D2E76AE68EF01EA7E9CA5E4561953F602EA9363DCC72428EB7AF93469B2EFE1A`; Result ZIP `E675FBCADC24465225C9A0EAA359EC55BD9D4B202A084C6D30B5B00EDDBF7E0F`.
- Frozen accepted QA: `DELIVERY/V1_2_0_FINAL/FINAL_CUSTOMER_RELEASE_REPORT.md`, `FINAL_QA_MATRIX.json`, `ARTIFACT_SHA256.txt`, `EVIDENCE/`, `VISUALS/`.
- Installed owner runtime last independently verified on `DESKTOP-35H391D`: **V25**, `C:\Users\lenovo\AppData\Local\Programs\Archestro\Meeting Vault\`, EXE SHA `76985810D7C9E8324BF0FCDC228277834CCEED7FC5674CEF3CB3042D9978EE81`. **Not yet V30**.

## Dependencies and data boundary

- Local models: Qwen3-4B-Q4_K_M.gguf (last installed 2,497,280,256 B, SHA `7485FE6F11AF29433BC51CAB58009521F205840F5B4AE3A32FA7F92E8534FDF5`), native-whisper; cloud Groq/DeepSeek optional, no V30 authenticated production test claim.
- Owner data root last verified: `C:\Users\lenovo\Documents\Archestro Meeting Vault\`, `Meetings\`, SQLite `System\meeting-vault.db`, settings/voice profiles/reports. Do NOT store personal raw content or keys in repo or client package.
- Current private data archive (D): `D:\ARCHESTRO_BACKUPS\MEETING_VAULT\CURRENT_V25_SINGLE_CANONICAL_RECOVERY\V25_OWNER_DATA_CONSISTENT_RECOVERY_20261202.zip`, SHA `74CF358352A54C901953E06CD55A4A1469F61D52EB51EBD6514A77A323F02ACF`; 987/987 isolated file-hash restore, SQLite integrity/FK PASS. This is **data**, not verified full installed application rollback.
- 541/541 migrated V25 app files SHA-identical to current V25, protected fallback; original OfflineUSB 67-entry historical archive includes one unique old self-contained EXE preserved under D historical unique folder. Do not delete prior to exact central gates.

## Reproduction recipe — *truthfully incomplete*

| Field | State |
|---|---|
| Exact solution/project file(s) and build invocation | **PARTIAL** — `source/Archestro.MeetingVault.csproj` is identified and a source-derived `dotnet publish` candidate is recorded below; exact historical invocation and 90-file package-staging/ZIP steps remain **NEEDS_RECOVERY** |
| Toolchain SDK global.json / external native tool versions | **PARTIAL** — Lenovo has .NET SDK 10.0.405; no accepted-release SDK pin/provenance or complete external native tool version manifest |
| Model/runtime input SHA and license manifest for clean offline 90-file package | **PARTIAL** — Lenovo V25 Qwen candidate hash verified; accepted V30 package entry hash unknown; native-whisper bridge/model/runtime provenance **NEEDS_RECOVERY** |
| Package installer commands, deterministic outputs, signing/license/privacy | **NEEDS_RECOVERY** |
| One existing canonical D source checkout, .git / untracked / ignored/unpushed files | **NEEDS_RECOVERY** — none found in bounded Lenovo D work or Documents\\Codex source probes; staged V25 1.4.0 snapshots have no `.git` and are not V30 |
| One existing approved D runtime+data destination and migrated bindings | **NEEDS_RECOVERY / NOT DEPLOYED** |
| Automated QA root ownership and teardown in approved runnable | **NEEDS_RECOVERY** — policy enforced only once code is changed/tested, not by this document |

Do not run a new full build during the `READ_ONLY_PLANNING` phase. When approved, recover the exact recipe, run only the affected acceptance and real installed-path checks, and freeze minimal evidence.

## Governance / successor pointer

- Canonical ONE TERA product BOOK and 16-row retention matrix: `BigD11-11/mohammed-personal-os` branch `codex/v28-owner-run-integration-20261005`, `80_PROJECTS_AND_PRODUCTS/ARCHESTRO_MEETING_VAULT/TECHNICAL_REFERENCE/MASTER_PRODUCT_ARCHITECTURE_HISTORY_AND_REUSE_BOOK.md` first 2026-12-04 section; `PROJECT_STATUS.md` / `CURRENT_HANDOFF.md`.
- Product repo `AGENTS.md` first 2026-12-04 section; D-drive/QA owner controlling System Learning contract `00_CONTROL/GLOBAL_QA_TEMP_ARTIFACT_LIFECYCLE_AND_DISK_RETENTION_CONTRACT_V1.md`.
- **NO new source implementation change or application release** is implied by creation of this builder reference.
- WORK_CURSOR: `MEETING_VAULT_FINAL_CLEANUP_PLAN_READY_FOR_MASTER`, `NEXT=locate V30 final artifact and existing D source/target via indexed evidence, verify whole V25 app rollback and obtain explicit runtime cutover approval`.
- QA_RUN_ID=NONE; QA_TEMP_ROOT=NONE; QA_TEMP_CLEANUP=NOT_APPLICABLE_PLANNING_ONLY; QA_LEFTOVERS=LEGACY_UNRETIRED; QA_RECLAIMED_BYTES=0; QA_RETENTION_EXCEPTION=source + accepted QA + tested owner data restore.

## 2026-12-09 — Customer package recovery search across all visible GitHub refs

Authenticated metadata-only GitHub API review of this repository found 10 branches, zero tags and zero Releases. Recursive tree-name checks across all 10 branch heads found no `ARCHSTRO_MEETING_VAULT_1_2_0_CUSTOMER_OFFLINE_PACKAGE.zip` or customer-offline package path. Exact filename and accepted package SHA-256 (`21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`) code searches both returned zero. This is bounded to currently visible repository refs/releases and does not prove absence in other accounts, storage, offline media or unindexed archives. No archive was downloaded. Package and reproducible build inputs remain `NEEDS_RECOVERY`; status remains **PARTIAL / NEEDS_RECOVERY**.
## 2026-12-09 — Lenovo SDK, model and native transcription input evidence

Read-only strict-host-key SSH confirmed `DESKTOP-35H391D\lenovo`. Lenovo has .NET SDK `10.0.405` and .NET 10.0.16 runtimes; this is a present toolchain candidate, not evidence that V30 was built with it. No `global.json` or exact historical publish invocation is in the inspected V30 source/release evidence.

V30 `source/Archestro.MeetingVault.csproj` targets `net10.0-windows` WPF; sets `RuntimeIdentifier=win-x64`, `SelfContained=true`, `PublishSingleFile=true`, `IncludeNativeLibrariesForSelfExtract=true`, `PublishTrimmed=false`; direct packages are Microsoft.Data.Sqlite 10.0.10, SQLitePCLRaw.bundle_e_sqlite3 2.1.12, NAudio 2.3.0, org.k2fsa.sherpa.onnx 1.13.5 and DocumentFormat.OpenXml 3.5.1. Lenovo NuGet cache has SQLite 10.0.12 and SQLitePCLRaw 2.1.12; NAudio, sherpa.onnx and OpenXML packages were absent in their exact cache paths. The release summary confirms `Release`, `win-x64`, self-contained, source commit `17f159d627df18c38b60f83cdf79d0a8b17f34d9` and timestamp `2026-10-06T12:04:26Z`, but omits the command and asset assembly steps.

**Source-derived command candidate only; NOT RUN and NOT ACCEPTED as the historical recipe:**
`dotnet publish source/Archestro.MeetingVault.csproj -c Release -r win-x64 -p:SourceCommit=17f159d627df18c38b60f83cdf79d0a8b17f34d9 -p:BuildTimestampUtc=2026-10-06T12:04:26Z`
The project properties provide the other publish settings. This does not reproduce or certify the 90-file package/hash; SDK pin, package restore lock/provenance, package staging/ZIP step and native/model inputs still need evidence.

The exact Qwen model in the installed Lenovo V25 application is `AI/Models/Qwen3-4B-Q4_K_M.gguf`, 2,497,280,256 bytes, SHA-256 `7485FE6F11AF29433BC51CAB58009521F205840F5B4AE3A32FA7F92E8534FDF5`. This confirms a usable local candidate with the previously recorded V25 hash, but the accepted V30 ZIP does not expose an entry-level model hash, so V30 package identity is unproven. V30 code looks first beside the app at `AI/Models`, then under its data root.

V30 native-whisper source requires `ArchestroTranscriptionBridge.exe` plus `models/ggml-large-v3-turbo-q5_0.bin`, `engine/Release/whisper-cli.exe`, `whisper.dll` and `ggml.dll` located through the bridge's ancestor tree. The published retry receipt proves only `bridgePresent=true`, not file hashes/paths. Bounded filename search of Lenovo `AppData/Local/Programs`, `Program Files` and `D:\\ARCHESTRO_APPS` found no bridge, whisper-cli, whisper.dll or transcription model; the `ggml.dll` hits were the V25 llama runtime and unrelated applications. Native-whisper payload provenance therefore remains `NEEDS_RECOVERY`.

Targeted Lenovo D inventory found only `BLACK_HOLE_FINAL_CLOSEOUT`, `BLACK_HOLE_V0_4`, `KNOWLEDGE_OS` directly under `D:\\ARCHESTRO_WORK`, and `BLACK_HOLE` under `D:\\ARCHESTRO_APPS`; the Meeting Vault source/runtime/data children remain absent. Exact project-file search in bounded `D:\\ARCHESTRO_WORK` and `C:\\Users\\lenovo\\Documents\\Codex` returned none. D parents exist but no approved MV child destination is established. Current C V25 app, profile and owner data remain the live fallback anchor; D's verified recovery remains DATA ONLY, and a standalone full V25 app/profile/DPAPI restore set is not proved. Do not read/copy settings or meeting data or treat additive V30 migrations as proof of V25 downgrade compatibility.

`D_BINDING_STATUS=HOLD_NO_SUPPORTED_PRODUCTION_BINDING`; proposed version-scoped `--data-root` support is a future source-controlled change only. It would isolate V30's D path from the old V25 Documents path; it requires a new build and targeted acceptance. The QA-named `ARCHESTRO_QA_DATA_ROOT` and shared Documents Junction remain rejected for production.
## 2026-12-09 — Existing Lenovo V25 source snapshots are not V30 source

Two already-existing staged source snapshots were found in bounded Archestro V25 Downloads candidates: `ARCHESTRO_V25_RTL_FUNCTIONAL_CLOSURE_OWNER_RUN_ONE_GO_2026-10-04` and `ARCHESTRO_V25_RTL_FUNCTIONAL_CLOSURE_OWNER_RUN_RESUME_R1_2026-10-04`. Each contains `src/Archestro.MeetingVault/Archestro.MeetingVault.csproj` (1,894 bytes), version `1.4.0`, target `net10.0-windows`, RID `win-x64`, and neither staged root has `.git`. Treat these as historical V25 source candidates only; they do not establish the current installed EXE's exact source commit, a dirty/untracked Git state, or V30 build input. No source files were modified and no build was run.
## 2026-12-09 — V25 source snapshots and Buzz discovery boundaries

The two staged V25 1.4.0 source snapshots on Lenovo each contain 81 source/config files with identical relative paths and SHA-256 values; only the generated `obj/project.assets.json` and `obj/Archestro.MeetingVault.csproj.nuget.dgspec.json` differ. Their `AppPaths.cs` both use `%Documents%\Archestro Meeting Vault`; this matches the V30 default path but the staged copies have no Git metadata and do not prove the current installed V25 EXE's exact source. Both V25 `SettingsService.cs` snapshots list app-base bridge paths, `V:\ArchestroRuntime` paths, and standard Buzz install paths. The exact standard Buzz paths under Lenovo LocalAppData/Programs (including `Buzz` and `Buzz-1.4.4`), LocalAppData/Buzz, Program Files and Program Files (x86) were absent; `rg` also found no `Buzz.exe` in `LocalAppData\Programs` or WinGet Links. Earlier bounded application-root filename checks found no `ArchestroTranscriptionBridge.exe`, `whisper-cli.exe`, `whisper.dll` or Whisper model. This leaves V30 native-whisper runtime provenance unresolved; do not treat unrelated `ggml.dll` files as the engine.

These V25 source snapshots are preserved historical candidates, not a second canonical source checkout; no edits, builds, copies or deletions were made. Keep the existing C V25 runtime/profile/data as the live rollback anchor. A complete independently restorable V25 app+profile/DPAPI set and safe post-V30 data rollback compatibility remain unproven.
## 2026-12-09 — Build-host SDK and NuGet cache comparison

On WORK, `dotnet` is present but `dotnet --list-sdks` returns zero SDKs; `C:\Program Files\dotnet\sdk`, `msbuild.exe` and the standard Visual Studio `vswhere.exe` were absent in the bounded probe. The NuGet global cache contains exact V30 versions of Microsoft.Data.Sqlite 10.0.10, SQLitePCLRaw.bundle_e_sqlite3 2.1.12, NAudio 2.3.0 and org.k2fsa.sherpa.onnx 1.13.5; DocumentFormat.OpenXml 3.5.1 is absent. Thus WORK has part of the package cache but no .NET SDK/build toolchain.

On Lenovo, .NET SDK 10.0.405 is installed, but its NuGet cache contains SQLite 10.0.12 rather than required 10.0.10, SQLitePCLRaw 2.1.12, and none of NAudio/sherpa/OpenXML at the pinned versions. Neither host currently has both an identified V30 source checkout and complete pinned build inputs in the bounded checks. Do not install an SDK, transfer NuGet packages, or create a source/build workspace under the current read-only planning/one-checkout constraint. A build should wait until an existing authorized checkout and a permitted, scoped output location are identified.
### Bounded V25 package-root follow-up

Exact-name searches of the two already-present Lenovo V25 owner-run roots (`ARCHESTRO_V25_RTL_FUNCTIONAL_CLOSURE_OWNER_RUN_ONE_GO_2026-10-04` and `...RESUME_R1...`) found no `ArchestroTranscriptionBridge.exe`, `Buzz.exe`, `whisper-cli.exe`, `whisper.dll`, `ggml-large-v3-turbo-q5_0.bin`, or additional Qwen model path. This does not prove absence elsewhere; it closes only these two known candidate roots. Native-whisper package recovery remains `NEEDS_RECOVERY`.

## 2026-12-09 — Production D binding and persisted-path migration boundary

Read-only review at source branch head ce0ef047ffce06303e2d04494cfd61d8f8d9f744 confirms the accepted V30 implementation has no production data-root option; AppPaths.Root defaults to %Documents%\Archestro Meeting Vault and only honors QA-named ARCHESTRO_QA_DATA_ROOT. The QA override is not a production owner-data binding.

The source also persists meeting file locations (FolderPath, RecordingPath, AudioPath, TranscriptPath, SrtPath) in SQLite, and persists configurable InboxPath plus direct/faster Whisper worker/model paths in AppSettings. Therefore a future version-scoped V30 D-root source change alone is insufficient: any approved copy-first migration must rebase and validate only the D copy's paths that point inside the moved tree, and explicitly retain or resolve configured external paths. V25's shared Documents root must remain on C. This is a source-derived migration constraint, not an implemented or accepted feature.

No source code, source checkout, build, install, data or QA was changed. BUILDER_MANIFEST=PARTIAL / NEEDS_RECOVERY; package/build/native inputs and rollback gates remain unresolved. PRODUCT_MUTATION_PREFLIGHT=HOLD; QA_RUN_ID=NONE; QA_TEMP_ROOT=NONE; QA_TEMP_CLEANUP=NOT_APPLICABLE_READ_ONLY; QA_LEFTOVERS=NONE_NEW; QA_RECLAIMED_BYTES=0.

## 2026-12-09 — Fail-closed startup requirement for a D data root

Read-only review of accepted implementation source confirms App.OnStartup calls AppPaths.Ensure() before normal startup routing, and Ensure creates directories. MeetingRepository construction calls Ensure and then Initialize(), which opens SQLite in WAL mode, creates or updates schema, and seeds categories. Adding a production root argument by itself could therefore initialize an empty database at a missing or mispointed D path.

A future V30-only root change must fail closed before directory or repository initialization until the copied D database and migration state are verified. Combine this with the already-recorded copy-only path rebase requirements for MeetingRecord and AppSettings. Actual owner DB/settings values remain unread and must be validated only within an authorized migration acceptance. No implementation, build, install, owner-data operation, or QA was performed.

BUILDER_MANIFEST=PARTIAL / NEEDS_RECOVERY; PRODUCT_MUTATION_PREFLIGHT=HOLD; QA_RUN_ID=NONE; QA_TEMP_ROOT=NONE; QA_TEMP_CLEANUP=NOT_APPLICABLE_READ_ONLY; QA_LEFTOVERS=NONE_NEW; QA_RECLAIMED_BYTES=0.

## 2026-12-09 — Bounded cross-repository GitHub artifact path search

Metadata/path-only search of all 150 branch heads in BigD11-11/mohammed-personal-os found six matching Meeting Vault/V30/V25 artifact paths, all known V28 owner-run or V28R2 result/source-and-proof ZIPs. No accepted V30 customer ZIP, ArchestroTranscriptionBridge.exe, ggml-large-v3-turbo-q5_0.bin or Qwen3-4B-Q4_K_M.gguf path was present. No ZIP/blob was downloaded.

Recursive Git tree path review of all branches in four adjacent accessible repositories also returned no exact target paths: mohammed-system-learning (13 branches), mohammed-live-os (14), mohammed-work-os (10), archestro-agent-os-runtime (1); none of the returned trees was marked truncated. The already completed all-ref review of this source repository likewise found no accepted package path. This is limited to these inspected GitHub repositories/refs; it does not establish absence in other accounts, storage or offline media.

Build and payload recovery remain open: BUILDER_MANIFEST=PARTIAL / NEEDS_RECOVERY; exact accepted package and full native/model provenance remain unresolved. No source code, build, runtime, owner data or QA artifacts were changed.

## 2026-12-09 — Lenovo V25 rollback evidence boundary

Read-only Lenovo metadata confirmed the actual Downloads known folder is `C:\Users\lenovo\Downloads`. The two named V25 owner-run ZIPs are 72,643 bytes each and contain no `project.assets.json`; they are not V25 build or app recovery inputs.

The existing D archive `V25_OWNER_DATA_CONSISTENT_RECOVERY_20261202.zip` is a 988-entry archive with a single `data/` root (987 entries), and its receipt records `V25_OWNER_DATA_ISOLATED_RESTORE_PASS`. Metadata-only listing shows one historical V13.8 executable nested under an `INSTALLED_PREVIOUS_BACKUP` path plus old ReleaseSetup_Source `project.assets.json`/runtimeconfig evidence. It is not a standalone V25 install/profile/DPAPI recovery, nor evidence of the V30 build graph. Nothing was extracted or executed; no meeting data/database content was read. Keep current C V25 and its profile/data as the fallback.

No current Meeting Vault runtime was identified in the bounded D application/data roots at the proposed `D:\ARCHESTRO_APPS\MEETING_VAULT` target. No target directory was created. Accepted V30 package/build/native recovery remains `PARTIAL / NEEDS_RECOVERY`; `PRODUCT_MUTATION_PREFLIGHT=HOLD`, B/C/D gated, and no test/QA was run.
## 2026-12-09 — V30 historical build-recipe evidence boundary

At branch HEAD `a297c764b4d0f47a6c0fef93f8ccdab82dc369da`, `DELIVERY/V1_2_0_FINAL/EVIDENCE/BUILD_PUBLISH_SUMMARY.txt` confirms `Release`, `win-x64`, self-contained, source commit `17f159d627df18c38b60f83cdf79d0a8b17f34d9`, timestamp `2026-10-06T12:04:26Z`, 0 errors/12 warnings, and final EXE/customer ZIP hashes. It does **not** record the exact publish CLI, SDK version, dependency restore graph or 90-file staging/ZIP command.

The release report points to `QA_EVIDENCE/V30/FINAL_BUILD_PUBLISH.txt`, but that exact file is absent from this branch tree. The available `QA_EVIDENCE/PUBLISH_20261005.log` writes under `Archestro_V27_BUILD_20261005`; it is V27 evidence and must not be treated as the V30 invocation. The branch also has no `global.json`, `source/packages.lock.json`, checked-in `source/obj/project.assets.json`, or `.github/workflows` build workflow. The project file pins direct package references and publish properties only. Existing V1.1 packaging scripts do not establish the V1.2/V30 staging recipe.

The recorded `dotnet publish` line remains a source-derived candidate, not a recovered historical command. Do not claim a reproducible V30 build or recreate the 90-file package from it. SDK pin/provenance, dependency restore inputs, package staging, and native/model payload provenance remain `NEEDS_RECOVERY`; no build or QA was run.
## 2026-12-09 — V30 build command not found in tracked source history

A targeted full-history review at source branch head `ef56e8c435ce4c85bad6c188b8a225343355eeef` covered tracked build/publish/package scripts and logs, V30 build-log/summary paths, `global.json`, and package lock paths. The V30 closeout commit `753cd01ce80c449ff2288bd67a9009f9c5dc87c2` added `BUILD_PUBLISH_SUMMARY.txt` and `PACKAGE_PRIVACY_SCAN.json`; no V30 CLI/build log or package staging script appears in the inspected history. The other tracked build/publish logs are V27/V28 evidence; the tracked package scripts are V1.1. This strengthens the bounded conclusion that the exact historic V30 command is not recoverable from this branch history, rather than merely absent from its current tree.

No build, test, model transfer or package reconstruction was attempted. Preserve `PARTIAL / NEEDS_RECOVERY` until approved build inputs and staging steps are evidenced from another already-authorized source.
## 2026-12-09 — Existing Lenovo V18/V24 salvage archive boundary

Metadata-only inspection of the one existing `D:\ARCHESTRO_BACKUPS\MEETING_VAULT\ONE_TERA_V18_V24_DATA_AND_SOURCE_SALVAGE_20261204.zip` found 679 entries / 9,635,921 expanded bytes. It contains no `Archestro.MeetingVault.exe`, `ArchestroTranscriptionBridge.exe`, `.csproj`, `global.json`, `project.assets.json`, `packages.lock.json`, Qwen `.gguf`, native Whisper model, `whisper.dll` or `ggml.dll` by exact-name/extension checks. The archive is 1,886,129 bytes and remains untouched; it was not extracted and no meeting contents were read. It adds no V25 full-app rollback or V30 build/native/model input.
## 2026-12-09 — Existing partial V25 runtime is not a complete restore

Metadata-only inspection of the already-retained `C:\ARCHESTRO_MIGRATION_INBOX\TARGET_APP_DELTA_20261005\MEETING_APP\Meeting Vault` confirms 483 files / 18 directories / 65,694,045 bytes. It contains `Archestro.MeetingVault.exe` (254,464 B), one runtimeconfig, one deps manifest, 447 DLLs and 24 EXEs. It has no `.csproj`, `project.assets.json`, `packages.lock.json`, Qwen `.gguf`, `ArchestroTranscriptionBridge.exe` or `whisper-cli.exe`. Existing recorded cohort evidence identifies it as the 483-file subset of the 541-file V25 app set; it is not a full independent app/profile/DPAPI restore. Keep it `TEMP_KEEP` pending adequate rollback or accepted D cutover. No files were copied, removed or opened; no owner data was read.
## 2026-12-09 — Lenovo V25 owner-run ZIP is not a recovery installer

Metadata-only inspection of the existing `ARCHESTRO_V25_RTL_FUNCTIONAL_CLOSURE_OWNER_RUN_ONE_GO_2026-10-04.zip` in Downloads found 17 entries / 322,117 expanded bytes: four `.cs`, two `.xaml`, six `.json`, two `.md`, one `.py`, one `.csv`, and `START_HERE.cmd`. It contains no EXE, DLL, `.csproj`, `project.assets.json`, `packages.lock.json`, SDK pin or model. It is a source/QA owner-run patch bundle, not a complete V25 install or app/profile recovery. The ZIP was not extracted or executed; no owner data was read.
## 2026-12-09 — V25 historical runner source path is unavailable

The owner-run patch's embedded `RUNNER.py` points its V24 source root to `V:\...`; current Lenovo has no `V:` drive, so that root and its project file do not exist. The runner's declared `dotnet.exe` path does exist, but this does not make the package runnable. Its stage graph copies user data, builds/publishes, backs up and mutates canonical source and installed app, launches the installed app, and provides in-run rollback. Do not execute this historical V25 runner in the current `READ_ONLY_PLANNING` phase. The small patch ZIP plus an unavailable V24 root is not an independent V25 restore package. No content was executed or changed.
## 2026-12-09 — Existing V25 Resume R1 output scope

The already-extracted Lenovo Resume R1 owner-run folder contains a historical staged source tree (87 files / 1,489,614 B, two `project.assets.json`, no `.git`), a six-file canonical source backup (257,073 B), and `BACKUP\INSTALL` (441 files / 65,966,988 B). The backup includes a V25 1.4.0 EXE whose SHA-256 matches the current C V25 EXE `76985810D7C9E8324BF0FCDC228277834CCEED7FC5674CEF3CB3042D9978EE81`. It lacks the Qwen model and native-whisper bridge/model/CLI. This is verified recovery evidence for the prior runner's overwritten-file set, not a full standalone V25 runtime/profile/DPAPI restore; the original C installation remains the complete live fallback. No contents were executed; no files were copied, modified or deleted.
## 2026-12-09 — Resume R1 persisted output boundary

A metadata-only check of the existing extracted Resume R1 run found 48 files / 428,572 B under `Result` (including one 75,214-byte `RESULT_TO_UPLOAD.zip`), 1,053 files / 73,605,558 B under the historical `_WORK\RUN_20261004_015605`, and no retained `publish` directory. The 441-file `BACKUP\INSTALL` set is generated by the runner from files under the publish tree that it is about to overwrite; it is not a complete copy of the installed application. The small Result ZIP is not an installer. Do not inspect its internal owner-data evidence or treat it as an app recovery package. These are pre-existing 2026-10-04 artifacts, not new QA outputs from this task; they were not cleaned or modified.
## 2026-12-09 — OfflineUSB manifest confirms Qwen candidate, not Whisper

Read the existing 67-entry SHA manifest at `D:\ARCHESTRO_BACKUPS\MEETING_VAULT\CHAT07_OFFLINEUSB_TO_LENOVO_V25_67_ENTRY_SHA_20261201.csv` without rehashing its files. Its `Qwen3-4B-Q4_K_M.gguf` row records 2,497,280,256 B and SHA-256 `7485FE6F11AF29433BC51CAB58009521F205840F5B4AE3A32FA7F92E8534FDF5`, with `installed_same_sha=True` and the same recorded installed hash. This confirms an existing Qwen candidate matching the installed V25 model; it does not prove the unavailable accepted V30 package's own entry hash. The exact-name search within this prior manifest returns no Whisper/bridge/CLI/native Whisper model rows. Its `ggml*.dll` and `llama*` entries are Llama runtime and do not satisfy V30 native-whisper requirements. No archive was opened or model copied; no 67-file hashes were recomputed.
## 2026-12-09 — V26 runtime owner-run ZIP does not supply native Whisper

Metadata-only inspection of the existing `ARCHESTRO_V26_RUNTIME_RECOVERY_OWNER_RUN_ONE_GO_2026-10-04.zip` in Lenovo Downloads found 66 entries / 21,601,584 expanded bytes. Exact entry-name checks returned no `ArchestroTranscriptionBridge.exe`, `whisper-cli.exe`, `whisper.dll`, `ggml-large-v3-turbo-q5_0.bin`, `.gguf`, `ggml*.dll`, sherpa/ONNX assets, application EXE, `.csproj` or `project.assets.json`. It does not supply the accepted V30 native/model payload or a build project. The ZIP was not extracted; no prior checks or hashes were rerun.

## 2026-12-09 — Lenovo SDK, package cache and source-path evidence

Authorized read-only SSH to `DESKTOP-35H391D\lenovo` confirmed .NET SDK `10.0.405`, `Microsoft.NETCore.App.Ref` `10.0.16`, and `Microsoft.WindowsDesktop.App.Ref` `10.0.16`. The accepted V30 project targets `net10.0-windows`, WPF, `win-x64`, self-contained single-file, with trimming disabled and native libraries self-extracted. Its direct package references are Microsoft.Data.Sqlite 10.0.10, SQLitePCLRaw.bundle_e_sqlite3 2.1.12, NAudio 2.3.0, org.k2fsa.sherpa.onnx 1.13.5 and DocumentFormat.OpenXml 3.5.1. Lenovo's existing NuGet cache contains only the exact SQLitePCLRaw bundle version; the other four exact versions are absent. No restore or publish was run.

The standard Lenovo source roots `C:\Users\lenovo\source\repos`, `C:\Users\lenovo\Documents\GitHub` and `C:\Users\lenovo\Documents\Projects` are absent. Bounded Meeting Vault source/app/work/data probes found no source checkout or runtime in `D:\ARCHESTRO_APPS`, `D:\ARCHESTRO_WORK`, `D:\ARCHESTRO_DATA`, or `D:\V`; the inspected `D:\V` is a different Hermes worktree. Approved candidate roots `D:\ARCHESTRO_APPS\MEETING_VAULT`, `D:\ARCHESTRO_DATA\MEETING_VAULT`, and `D:\ARCHESTRO_WORK\MEETING_VAULT` are absent. The existing `D:\ARCHESTRO_BACKUPS\MEETING_VAULT\CURRENT_V25_SINGLE_CANONICAL_RECOVERY` remains a data-recovery keeper, not an application install. No target was created and no owner data was opened.

The source-derived publish recipe is `dotnet publish source\Archestro.MeetingVault.csproj -c Release -r win-x64 --self-contained true -p:InternalBuild=V30 -p:SourceCommit=17f159d627df18c38b60f83cdf79d0a8b17f34d9 -p:BuildTimestampUtc=2026-10-06T12:04:26Z`; the project itself sets single-file, native-library inclusion, no trimming and debug-symbol suppression. This is a candidate invocation, not the recovered historical command: the branch has no SDK pin, lock file, restored `project.assets.json`, exact V30 build log, dependency graph or 90-file staging/ZIP recipe. Current source tree contains no native/model payload files by tracked filename; the Qwen candidate is the already-recorded OfflineUSB model, while native-Whisper payload provenance is still missing. Do not claim binary reproduction or recreate the customer ZIP from this command. No build, restore, test, install or QA artifact was created.

`SOURCE_PATH_STATUS=GITHUB_CANONICAL; NO_LENOVO_CHECKOUT_FOUND_IN_BOUNDED_ROOTS`; `LENOVO_D_APPROVED_APP_DATA_TARGETS=ABSENT`; `DOTNET_SDK=10.0.405`; `DOTNET_TARGETING_PACKS=10.0.16`; `NUGET_PINNED_CACHE=1_OF_5`; `V30_BUILD_RECIPE=SOURCE_DERIVED_CANDIDATE_ONLY`; `V30_NATIVE_WHISPER=NEEDS_RECOVERY`; `CURRENT_PHASE=MV_BATCH_A_LOCAL_SOURCE_AND_BUILD_RECOVERY`; `BLOCKER_OR_HOLD=V30 package dependency restore and 90-file staging inputs incomplete; native-Whisper payload missing; V25 full app/profile/DPAPI rollback unproven; D production binding proposal-only`; `NEXT_EXACT_ACTION=continue from existing indexed native/model/recovery assets; do not create a checkout, target root or model copy`; `QA_RUN_ID=NONE`; `QA_TEMP_ROOT=NONE`; `QA_TEMP_CLEANUP=NOT_APPLICABLE_READ_ONLY`; `QA_LEFTOVERS=NONE_NEW`; `QA_RECLAIMED_BYTES=0`; `QA_RETENTION_EXCEPTION=EXISTING_C_V25_AND_D_OWNER_RECOVERY_KEEPERS`.

## 2026-12-09 — Full-closeout package and native-whisper prerequisite disposition

Owner final scope sets `FULL_CLOSEOUT` as the destination; `FAST_KEEP_CURRENT` is only the safe interim state. On identity-verified Lenovo, the exact accepted customer ZIP filename was checked in the four previously authorized known release paths and was absent in all four. Expected archive size is 3,763,321,163 bytes; expected SHA-256 is `21128AC9A9914937611799D9837309BD2917E8956DC25044A42141D327185DCF`. `V30_PACKAGE_STATUS=NOT_FOUND_IN_BOUNDED_KNOWN_RELEASE_PATHS; STOP_SEARCH`.

The accepted source ZIP and inspected V25/OfflineUSB manifest contain no `ArchestroTranscriptionBridge.exe`, `models/ggml-large-v3-turbo-q5_0.bin`, `engine/Release/whisper-cli.exe`, `whisper.dll`, or `ggml.dll` required by the accepted `SystemQaService` native runtime resolver. The V30 release evidence authenticates an aggregate 90-file archive result but lacks the per-file staging/hash manifest. Existing Qwen bytes are a V30 candidate only; the V30 archive's Qwen entry hash is unknown. Thus accepted source plus currently indexed authorized assets cannot reconstruct a complete offline V30 archive or justify hash-equivalence. Direct NuGet versions are known; the full transitive restore graph and actual package signatures are not verified. No partial build, restore, or package was created.

Build and operational gates remain HOLD: full V25 app/profile/DPAPI rollback is not established by the data-only restore keeper; the supported production D data-root binding is absent; the current C V25 runtime/data remain protected. Do not install or migrate. Bounded package search is closed; do not repeat or widen it without a new verified lead. `QA_RUN_ID=NONE`; `QA_TEMP_ROOT=NONE`; `QA_LEFTOVERS=NONE_NEW`; `QA_RECLAIMED_BYTES=0`.
## 2026-12-10 — V30 fail-closed D data-root implementation and source verification

Implemented on isolated branch `codex/mv-v30-d-data-root-20261210`, based on the accepted source line. Production V30 selects only `D:\ARCHESTRO_DATA\MEETING_VAULT`, fails closed before app data access if the root/marker/database/settings are absent or invalid, rejects reparse points and conflicting marker/database authority, validates persisted meeting paths against the D authority and protected legacy C roots, and rejects settings paths into V25. V25 continues resolving its existing Documents root and ignores the V30 production override. Explicit QA mode uses its separately supplied root and rejects overlap with production. No shared Documents Junction is used.

Lenovo `DESKTOP-35H391D\lenovo` SDK 10.0.405 successfully built the source project in Release/win-x64 with `--no-restore` after restore of the project graph using package signature validation configured with pinned signer certificates. Build result: 0 errors, 12 warnings (existing nullable/unused-field warnings); no warning was attributed to the new files. The synthetic-only `--data-root-contract-self-test` passed 15 checks covering version isolation, missing/relative/wrong roots, QA separation, missing D tree/database/marker non-creation, marker and DB authority, persisted paths, protected V25 settings, and reparse rejection. This is source contract evidence only; no installed V30, real D root, owner-data read/write, cutover, Golden QA or rollback test occurred.

QA was bounded to `D:\ARCHESTRO_QA\MEETING_VAULT_V30_DATA_ROOT_20261210` (`QA_RUN_ID=MV-V30-DROOT-20261210-01`, ceiling 4 GiB; D free-space floor 50 GiB). It contained 1,607 files / 1,130,280,545 bytes at teardown, including one synthetic reparse fixture. The task-created link and exact QA root were removed; the newly created empty parent was also removed. Remote verification: QA root absent, parent absent, `QA_LEFTOVERS=0`, `QA_RECLAIMED_BYTES=1130280545`.

The production D data root remains absent. Native Whisper bridge/model/CLI inputs and accepted package per-entry manifest/build provenance remain unresolved; the exact accepted customer ZIP remains not found in bounded known paths. The C V25 install and owner data were untouched. `NEXT=preserve code as an unpromoted source change; recover lawful native Whisper assets and full V25 app/profile rollback, then prepare exact owner approval packet before any cutover.`
