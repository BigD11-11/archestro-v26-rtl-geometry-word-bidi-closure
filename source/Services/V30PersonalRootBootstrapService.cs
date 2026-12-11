using System.Reflection;
using System.Text.Json;
using Microsoft.Data.Sqlite;

namespace Archestro.MeetingVault.Services;

/// <summary>Explicit, one-time creation of a fresh personal V30 data authority.</summary>
public static class V30PersonalRootBootstrapService
{
    private const string LegacyDataRelative = @"Documents\Archestro Meeting Vault";
    private const string LegacyRuntimeRelative = @"AppData\Local\Programs\Archestro\Meeting Vault";

    public sealed record Receipt(string Status, string Product, string CustomerVersion, string InternalBuild,
        string DataRoot, string Database, string Settings, string AuthorityId);

    public static Receipt Initialize(string? targetRoot = null)
    {
        var build = AppPaths.GetInternalBuild();
        var version = Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(x => x.Key.Equals("CustomerVersion", StringComparison.OrdinalIgnoreCase))?.Value ?? "";
        return InitializeCore(build, version, targetRoot ?? AppPaths.V30ProductionRoot, AppPaths.V30ProductionRoot);
    }

    internal static Receipt InitializeSynthetic(string build, string version, string targetRoot, string approvedRoot) =>
        InitializeCore(build, version, targetRoot, approvedRoot);

    private static Receipt InitializeCore(string build, string version, string targetRoot, string approvedRoot)
    {
        if (!build.Equals("V30", StringComparison.OrdinalIgnoreCase) || version != "1.2.0")
            throw new InvalidOperationException("Bootstrap is available only in customer 1.2.0 internal build V30.");

        var root = AppPaths.ResolveAbsoluteCanonicalPath(targetRoot, "bootstrap target");
        if (!AppPaths.PathsEqual(root, approvedRoot))
            throw new InvalidOperationException("Bootstrap target does not match the approved V30 production root.");
        var legacyData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), LegacyDataRelative);
        var legacyRuntime = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), LegacyRuntimeRelative);
        if (AppPaths.IsWithinRoot(root, legacyData) || AppPaths.IsWithinRoot(legacyData, root) ||
            AppPaths.IsWithinRoot(root, legacyRuntime) || AppPaths.IsWithinRoot(legacyRuntime, root))
            throw new InvalidOperationException("Bootstrap target overlaps a protected legacy location.");
        AppPaths.AssertNoReparseAncestors(root);
        if (Directory.Exists(root) || File.Exists(root))
            throw new InvalidOperationException("Bootstrap target already exists; existing authority is never modified.");

        var parent = Path.GetDirectoryName(root) ?? throw new InvalidOperationException("Bootstrap target has no parent directory.");
        if (!Directory.Exists(parent))
            throw new DirectoryNotFoundException("The approved data-volume parent directory must already exist.");
        AppPaths.AssertNoReparseAncestors(parent);
        var stagingRoot = Path.Combine(parent, ".MEETING_VAULT_V30_BOOTSTRAP_" + Guid.NewGuid().ToString("N"));
        var authorityId = Guid.NewGuid();
        var published = false;
        try
        {
            Directory.CreateDirectory(stagingRoot);
            AppPaths.AssertNoReparseAncestors(stagingRoot);
            Directory.CreateDirectory(Path.Combine(stagingRoot, "System"));
            Directory.CreateDirectory(Path.Combine(stagingRoot, "Meetings"));
            Directory.CreateDirectory(Path.Combine(stagingRoot, "Inbox"));
            Directory.CreateDirectory(Path.Combine(stagingRoot, "Logs"));
            foreach (var relative in new[] { @"System\SpeakerModels", @"System\PeoplePhotos", @"System\PeopleVoiceSamples",
                         @"System\Intelligence", @"System\AI", @"System\AI\llama", @"System\AI\Models" })
                Directory.CreateDirectory(Path.Combine(stagingRoot, relative));

            File.WriteAllText(Path.Combine(stagingRoot, "System", "settings.json"), SettingsService.SerializePersonalBootstrapDefaults());

            var databasePath = Path.Combine(stagingRoot, "System", "meeting-vault.db");
            _ = new MeetingRepository(databasePath, skipPathInitialization: true);
            using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder
                   { DataSource = databasePath, Pooling = false }.ToString()))
            {
                connection.Open();
                using var command = connection.CreateCommand();
                command.CommandText = "CREATE TABLE app_storage_authority(authority_id TEXT NOT NULL); INSERT INTO app_storage_authority(authority_id) VALUES($id);";
                command.Parameters.AddWithValue("$id", authorityId.ToString("D"));
                command.ExecuteNonQuery();
            }

            var marker = new V30DataRootAuthorityService.V30DataRootMarker
            {
                SchemaVersion = 1, Product = "Archestro Meeting Vault", CustomerVersion = "1.2.0", InternalBuild = "V30",
                DataRoot = root, DatabaseRelativePath = @"System\meeting-vault.db",
                SettingsRelativePath = @"System\settings.json", AuthorityId = authorityId.ToString("D")
            };
            File.WriteAllText(Path.Combine(stagingRoot, AppPaths.V30CutoverMarkerName),
                JsonSerializer.Serialize(marker, new JsonSerializerOptions { WriteIndented = true }));

            // MeetingRepository's disposed connections may still be retained by SQLite pooling.
            SqliteConnection.ClearAllPools();

            // Same-volume directory rename publishes the fully prepared authority atomically.
            Directory.Move(stagingRoot, root);
            published = true;
            AppPaths.ValidatePreparedV30Root(root, approvedRoot);
            V30DataRootAuthorityService.ValidateSettingsPaths(Path.Combine(root, "System", "settings.json"), root);
            V30DataRootAuthorityService.ValidateDatabaseAuthority(Path.Combine(root, "System", "meeting-vault.db"), root, legacyData, legacyRuntime);
            return new Receipt("PASS", "Archestro Meeting Vault", "1.2.0", "V30", root,
                @"System\meeting-vault.db", @"System\settings.json", authorityId.ToString("D"));
        }
        catch
        {
            // Only remove a root this invocation proved absent and created itself.
            if (published && Directory.Exists(root) && (File.GetAttributes(root) & FileAttributes.ReparsePoint) == 0)
            {
                AppPaths.AssertNoReparseAncestors(root);
                Directory.Delete(root, recursive: true);
            }
            else if (Directory.Exists(stagingRoot) && (File.GetAttributes(stagingRoot) & FileAttributes.ReparsePoint) == 0)
            {
                AppPaths.AssertNoReparseAncestors(stagingRoot);
                Directory.Delete(stagingRoot, recursive: true);
            }
            throw;
        }
    }
}
