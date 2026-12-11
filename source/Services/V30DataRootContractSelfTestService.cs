using System.Diagnostics;
using System.Text.Json;
using Archestro.MeetingVault.Models;
using Microsoft.Data.Sqlite;

namespace Archestro.MeetingVault.Services;

/// <summary>Synthetic-only contract fixtures for the V30 production/QA path boundary.</summary>
public static class V30DataRootContractSelfTestService
{
    public static void Run(string qaRoot, string outputPath)
    {
        if (!AppPaths.IsWithinRoot(outputPath, qaRoot))
            throw new InvalidOperationException("The QA receipt must remain inside the task-owned root.");

        var checks = new List<string>();
        var fixtureRoot = Path.Combine(qaRoot, "contract-fixtures");
        var approvedFixtureRoot = Path.Combine(fixtureRoot, "approved-production-root");
        var documentsFixtureRoot = Path.Combine(fixtureRoot, "documents");
        Directory.CreateDirectory(fixtureRoot);

        Check("V25 ignores V30 production override and keeps its document root", () =>
        {
            var resolved = AppPaths.ResolveRoot("V25", null, AppPaths.V30ProductionRoot, false, documentsFixtureRoot, AppPaths.V30ProductionRoot);
            Require(AppPaths.PathsEqual(resolved, Path.Combine(documentsFixtureRoot, "Archestro Meeting Vault")), "V25 root changed.");
        });
        Check("V30 missing production override fails closed", () =>
            ExpectFailure(() => AppPaths.ResolveRoot("V30", null, null, false, documentsFixtureRoot, AppPaths.V30ProductionRoot)));
        Check("V30 relative production override fails closed", () =>
            ExpectFailure(() => AppPaths.ResolveRoot("V30", null, @"D:relative", false, documentsFixtureRoot, AppPaths.V30ProductionRoot)));
        Check("V30 wrong production drive/path fails closed", () =>
            ExpectFailure(() => AppPaths.ResolveRoot("V30", null, @"C:\MeetingVault", false, documentsFixtureRoot, AppPaths.V30ProductionRoot)));
        Check("Production invocation ignores a supplied QA root", () =>
        {
            var resolved = AppPaths.ResolveRoot("V30", Path.Combine(fixtureRoot, "qa"), AppPaths.V30ProductionRoot, false, documentsFixtureRoot, AppPaths.V30ProductionRoot);
            Require(AppPaths.PathsEqual(resolved, AppPaths.V30ProductionRoot), "A QA root redirected production data.");
        });
        Check("QA root is disjoint from production root", () =>
        {
            var qa = Path.Combine(fixtureRoot, "qa");
            var resolved = AppPaths.ResolveRoot("V30", qa, AppPaths.V30ProductionRoot, true, documentsFixtureRoot, AppPaths.V30ProductionRoot);
            Require(AppPaths.PathsEqual(resolved, qa), "QA root did not resolve exactly.");
            ExpectFailure(() => AppPaths.ResolveRoot("V30", Path.Combine(AppPaths.V30ProductionRoot, "qa"), AppPaths.V30ProductionRoot, true, documentsFixtureRoot, AppPaths.V30ProductionRoot));
            ExpectFailure(() => AppPaths.ResolveRoot("V30", fixtureRoot, fixtureRoot, true, documentsFixtureRoot, fixtureRoot));
        });
        Check("Missing production root is not created by preflight", () =>
        {
            var missing = Path.Combine(fixtureRoot, "must-remain-absent");
            ExpectFailure(() => AppPaths.ValidatePreparedV30Root(missing, missing));
            Require(!Directory.Exists(missing), "Preflight created the production root.");
        });

        var authorityId = Guid.NewGuid();
        CreatePreparedFixture(approvedFixtureRoot, authorityId, Path.Combine(approvedFixtureRoot, "Meetings", "synthetic-meeting"));
        Check("Prepared D-root marker, folders, database, settings, and database authority pass", () =>
        {
            AppPaths.ValidatePreparedV30Root(approvedFixtureRoot, approvedFixtureRoot);
            V30DataRootAuthorityService.ValidateSettingsPaths(Path.Combine(approvedFixtureRoot, "System", "settings.json"), approvedFixtureRoot);
            V30DataRootAuthorityService.ValidateDatabaseAuthority(
                Path.Combine(approvedFixtureRoot, "System", "meeting-vault.db"), approvedFixtureRoot,
                Path.Combine(fixtureRoot, "legacy-owner-data"), Path.Combine(fixtureRoot, "legacy-v25-runtime"));
        });
        Check("Missing database is rejected before SQLite can create it", () =>
        {
            var database = Path.Combine(approvedFixtureRoot, "System", "meeting-vault.db");
            File.Delete(database);
            ExpectFailure(() => AppPaths.ValidatePreparedV30Root(approvedFixtureRoot, approvedFixtureRoot));
            Require(!File.Exists(database), "Preflight recreated the database.");
            RewriteFixtureDatabase(approvedFixtureRoot, authorityId, Path.Combine(approvedFixtureRoot, "Meetings", "synthetic-meeting"));
        });
        Check("Missing cutover marker is rejected without creating one", () =>
        {
            var markerPath = Path.Combine(approvedFixtureRoot, AppPaths.V30CutoverMarkerName);
            File.Delete(markerPath);
            ExpectFailure(() => AppPaths.ValidatePreparedV30Root(approvedFixtureRoot, approvedFixtureRoot));
            Require(!File.Exists(markerPath), "Preflight recreated the cutover marker.");
            WriteMarker(approvedFixtureRoot, authorityId);
        });
        Check("Cutover marker product mismatch is rejected", () =>
        {
            var markerPath = Path.Combine(approvedFixtureRoot, AppPaths.V30CutoverMarkerName);
            var marker = new V30DataRootAuthorityService.V30DataRootMarker
            {
                SchemaVersion = 1, Product = "Different Product", CustomerVersion = "1.2.0", InternalBuild = "V30",
                DataRoot = approvedFixtureRoot, DatabaseRelativePath = @"System\meeting-vault.db",
                SettingsRelativePath = @"System\settings.json", AuthorityId = authorityId.ToString("D")
            };
            File.WriteAllText(markerPath, JsonSerializer.Serialize(marker));
            ExpectFailure(() => AppPaths.ValidatePreparedV30Root(approvedFixtureRoot, approvedFixtureRoot));
            WriteMarker(approvedFixtureRoot, authorityId);
        });
        Check("Database authority mismatch blocks startup", () =>
        {
            RewriteFixtureDatabase(approvedFixtureRoot, Guid.NewGuid(), Path.Combine(approvedFixtureRoot, "Meetings", "synthetic-meeting"));
            ExpectFailure(() => V30DataRootAuthorityService.ValidateDatabaseAuthority(
                Path.Combine(approvedFixtureRoot, "System", "meeting-vault.db"), approvedFixtureRoot,
                Path.Combine(fixtureRoot, "legacy-owner-data"), Path.Combine(fixtureRoot, "legacy-v25-runtime")));
            RewriteFixtureDatabase(approvedFixtureRoot, authorityId, Path.Combine(approvedFixtureRoot, "Meetings", "synthetic-meeting"));
        });
        Check("Persisted meeting paths outside the D authority are rejected", () =>
        {
            RewriteFixtureDatabase(approvedFixtureRoot, authorityId, Path.Combine(fixtureRoot, "outside-meeting"));
            ExpectFailure(() => V30DataRootAuthorityService.ValidateDatabaseAuthority(
                Path.Combine(approvedFixtureRoot, "System", "meeting-vault.db"), approvedFixtureRoot,
                Path.Combine(fixtureRoot, "legacy-owner-data"), Path.Combine(fixtureRoot, "legacy-v25-runtime")));
            RewriteFixtureDatabase(approvedFixtureRoot, authorityId, Path.Combine(approvedFixtureRoot, "Meetings", "synthetic-meeting"));
            ExpectFailure(() => V30DataRootAuthorityService.ValidatePersistedPath(
                @"..\outside.wav", approvedFixtureRoot, Path.Combine(fixtureRoot, "legacy-owner-data"), Path.Combine(fixtureRoot, "legacy-v25-runtime"), false));
        });
        Check("Persisted settings cannot point into the protected V25 install", () =>
        {
            var legacyV25 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Archestro", "Meeting Vault", "Archestro.MeetingVault.exe");
            ExpectFailure(() => V30DataRootAuthorityService.ValidateSettingsPaths(new AppSettings { BuzzExe = legacyV25 }));
        });
        Check("Directory symlink/junction reparse point is rejected", () =>
        {
            var target = Path.Combine(fixtureRoot, "reparse-target");
            var link = Path.Combine(fixtureRoot, "reparse-link");
            Directory.CreateDirectory(target);
            CreateDirectoryLink(link, target);
            try
            {
                AppPaths.AssertNoReparseAncestors(Path.Combine(link, "child"));
                throw new InvalidDataException("A synthetic reparse path unexpectedly passed.");
            }
            catch (InvalidDataException ex) when (ex.Message.Contains("reparse", StringComparison.OrdinalIgnoreCase)) { }
        });
        Check("Personal bootstrap initializes a fresh synthetic root and validates its authority", () =>
        {
            var bootstrapRoot = Path.Combine(fixtureRoot, "bootstrap-fresh");
            var receipt = V30PersonalRootBootstrapService.InitializeSynthetic("V30", "1.2.0", bootstrapRoot, bootstrapRoot);
            Require(receipt.Status == "PASS" && Directory.Exists(Path.Combine(bootstrapRoot, "Meetings")), "Bootstrap receipt or folders are missing.");
            AppPaths.ValidatePreparedV30Root(bootstrapRoot, bootstrapRoot);
            V30DataRootAuthorityService.ValidateSettingsPaths(Path.Combine(bootstrapRoot, "System", "settings.json"), bootstrapRoot);
            V30DataRootAuthorityService.ValidateDatabaseAuthority(Path.Combine(bootstrapRoot, "System", "meeting-vault.db"), bootstrapRoot,
                Path.Combine(fixtureRoot, "legacy-owner-data"), Path.Combine(fixtureRoot, "legacy-v25-runtime"));
        });
        Check("Personal bootstrap rerun refuses and preserves existing authority", () =>
        {
            var bootstrapRoot = Path.Combine(fixtureRoot, "bootstrap-fresh");
            var marker = Path.Combine(bootstrapRoot, AppPaths.V30CutoverMarkerName);
            var before = File.ReadAllBytes(marker);
            ExpectFailure(() => V30PersonalRootBootstrapService.InitializeSynthetic("V30", "1.2.0", bootstrapRoot, bootstrapRoot));
            Require(before.SequenceEqual(File.ReadAllBytes(marker)), "Rerun changed existing authority marker.");
        });
        Check("Personal bootstrap rejects wrong target and non-V30 build", () =>
        {
            var root = Path.Combine(fixtureRoot, "bootstrap-wrong");
            ExpectFailure(() => V30PersonalRootBootstrapService.InitializeSynthetic("V30", "1.2.0", root, Path.Combine(fixtureRoot, "approved")));
            ExpectFailure(() => V30PersonalRootBootstrapService.InitializeSynthetic("V25", "1.2.0", root, root));
            Require(!Directory.Exists(root), "Rejected bootstrap created a root.");
        });
        Check("Personal bootstrap refuses nonempty roots without modifying them", () =>
        {
            var root = Path.Combine(fixtureRoot, "bootstrap-nonempty");
            Directory.CreateDirectory(root);
            var sentinel = Path.Combine(root, "sentinel");
            File.WriteAllText(sentinel, "synthetic");
            ExpectFailure(() => V30PersonalRootBootstrapService.InitializeSynthetic("V30", "1.2.0", root, root));
            Require(File.ReadAllText(sentinel) == "synthetic", "Nonempty target changed.");
        });
        Check("Personal bootstrap rejects reparse targets and leaves their target untouched", () =>
        {
            var actual = Path.Combine(fixtureRoot, "bootstrap-link-target");
            var link = Path.Combine(fixtureRoot, "bootstrap-link");
            Directory.CreateDirectory(actual);
            CreateDirectoryLink(link, actual);
            ExpectFailure(() => V30PersonalRootBootstrapService.InitializeSynthetic("V30", "1.2.0", link, link));
            Require(!File.Exists(Path.Combine(actual, "System", "settings.json")), "Reparse target was modified.");
        });
        Check("Personal bootstrap keeps protected legacy fixture unchanged", () =>
        {
            var legacy = Path.Combine(fixtureRoot, "legacy-owner-data");
            Directory.CreateDirectory(legacy);
            var sentinel = Path.Combine(legacy, "keep.txt");
            File.WriteAllText(sentinel, "protected synthetic fixture");
            _ = V30PersonalRootBootstrapService.InitializeSynthetic("V30", "1.2.0", Path.Combine(fixtureRoot, "bootstrap-legacy-check"), Path.Combine(fixtureRoot, "bootstrap-legacy-check"));
            Require(File.ReadAllText(sentinel) == "protected synthetic fixture", "Protected legacy fixture changed.");
        });

        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outputPath))!);
        File.WriteAllText(outputPath, JsonSerializer.Serialize(new
        {
            status = "PASS",
            testLayer = "SYNTHETIC_SOURCE_CONTRACT_FIXTURES",
            sourceBuild = AppPaths.GetInternalBuild(),
            checkCount = checks.Count,
            checks
        }, new JsonSerializerOptions { WriteIndented = true }));

        void Check(string name, Action action)
        {
            try { action(); }
            catch (Exception ex) { throw new InvalidDataException($"Contract check failed: {name}. {ex.Message}", ex); }
            checks.Add("PASS: " + name);
        }
    }

    private static void CreatePreparedFixture(string root, Guid authorityId, string meetingFolder)
    {
        foreach (var directory in new[]
        {
            "Meetings", "Inbox", "System", "Logs", @"System\SpeakerModels", @"System\PeoplePhotos", @"System\PeopleVoiceSamples",
            @"System\Intelligence", @"System\AI", @"System\AI\llama", @"System\AI\Models"
        })
            Directory.CreateDirectory(Path.Combine(root, directory));
        File.WriteAllText(Path.Combine(root, "System", "settings.json"), JsonSerializer.Serialize(new AppSettings()));
        WriteMarker(root, authorityId);
        RewriteFixtureDatabase(root, authorityId, meetingFolder);
    }

    private static void WriteMarker(string root, Guid authorityId)
    {
        var marker = new V30DataRootAuthorityService.V30DataRootMarker
        {
            SchemaVersion = 1,
            Product = "Archestro Meeting Vault",
            CustomerVersion = "1.2.0",
            InternalBuild = "V30",
            DataRoot = Path.GetFullPath(root),
            DatabaseRelativePath = @"System\meeting-vault.db",
            SettingsRelativePath = @"System\settings.json",
            AuthorityId = authorityId.ToString("D")
        };
        File.WriteAllText(Path.Combine(root, AppPaths.V30CutoverMarkerName), JsonSerializer.Serialize(marker));
    }

    private static void RewriteFixtureDatabase(string root, Guid authorityId, string meetingFolder)
    {
        var databasePath = Path.Combine(root, "System", "meeting-vault.db");
        if (File.Exists(databasePath)) File.Delete(databasePath);
        using var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = databasePath, Pooling = false }.ToString());
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "CREATE TABLE app_storage_authority(authority_id TEXT NOT NULL); INSERT INTO app_storage_authority(authority_id) VALUES($authority); CREATE TABLE meetings(folder_path TEXT NOT NULL, recording_path TEXT NOT NULL, audio_path TEXT NOT NULL, transcript_path TEXT NOT NULL, srt_path TEXT NOT NULL); INSERT INTO meetings(folder_path,recording_path,audio_path,transcript_path,srt_path) VALUES($folder,'','','','');";
        command.Parameters.AddWithValue("$authority", authorityId.ToString("D"));
        command.Parameters.AddWithValue("$folder", meetingFolder);
        command.ExecuteNonQuery();
    }

    private static void CreateDirectoryLink(string link, string target)
    {
        try
        {
            Directory.CreateSymbolicLink(link, target);
        }
        catch (UnauthorizedAccessException)
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = $"/d /c mklink /J \"{link}\" \"{target}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            }) ?? throw new InvalidOperationException("Could not create the synthetic reparse fixture.");
            process.WaitForExit(5000);
            if (!process.HasExited || process.ExitCode != 0 || !Directory.Exists(link))
                throw new InvalidOperationException("Could not create the synthetic reparse fixture.");
        }
    }

    private static void ExpectFailure(Action action)
    {
        try { action(); }
        catch (Exception) { return; }
        throw new InvalidDataException("A negative V30 data-root fixture unexpectedly passed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidDataException(message);
    }
}
