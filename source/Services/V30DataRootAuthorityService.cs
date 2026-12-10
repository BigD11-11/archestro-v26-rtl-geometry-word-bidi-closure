using System.Text.Json;
using Archestro.MeetingVault.Models;
using Microsoft.Data.Sqlite;

namespace Archestro.MeetingVault.Services;

/// <summary>Read-only startup guard for the pre-provisioned V30 D data authority.</summary>
public static class V30DataRootAuthorityService
{
    public static void Validate()
    {
        if (!AppPaths.IsV30Production)
            throw new InvalidOperationException("The V30 production authority check is only valid for the V30 production root.");

        AppPaths.ValidatePreparedV30Root(AppPaths.Root, AppPaths.V30ProductionRoot);
        ValidateSettingsPaths(AppPaths.Settings, AppPaths.Root);
        ValidateDatabaseAuthority(AppPaths.Database, AppPaths.Root,
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Archestro Meeting Vault"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Archestro", "Meeting Vault"));
    }

    internal static void ValidateSettingsPaths(string settingsPath, string dataRoot)
    {
        if (!AppPaths.IsWithinRoot(settingsPath, dataRoot))
            throw new InvalidDataException("The V30 settings file is outside its selected data authority.");
        AppPaths.AssertNoReparseAncestors(settingsPath);
        var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(settingsPath))
            ?? throw new InvalidDataException("V30 settings are invalid.");
        ValidateSettingsPaths(settings);
        _ = dataRoot; // Settings can intentionally point to external inboxes/tools; legacy roots are rejected below.
    }

    internal static void ValidateSettingsPaths(AppSettings settings)
    {
        var oldDataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Archestro Meeting Vault");
        var oldV25Runtime = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Archestro", "Meeting Vault");

        ValidateSettingPath(settings.InboxPath, oldDataRoot, oldV25Runtime, "InboxPath");
        ValidateSettingPath(settings.BuzzExe, oldDataRoot, oldV25Runtime, "BuzzExe");
        ValidateSettingPath(settings.FfmpegExe, oldDataRoot, oldV25Runtime, "FfmpegExe");
        ValidateSettingPath(settings.DirectWhisperPythonExe, oldDataRoot, oldV25Runtime, "DirectWhisperPythonExe");
        ValidateSettingPath(settings.DirectWhisperWorkerPath, oldDataRoot, oldV25Runtime, "DirectWhisperWorkerPath");
        ValidateSettingPath(settings.DirectWhisperModelPath, oldDataRoot, oldV25Runtime, "DirectWhisperModelPath");
        ValidateSettingPath(settings.FasterWhisperWorkerPath, oldDataRoot, oldV25Runtime, "FasterWhisperWorkerPath");
        ValidateSettingPath(settings.FasterWhisperModelPath, oldDataRoot, oldV25Runtime, "FasterWhisperModelPath");
    }

    internal static void ValidateDatabaseAuthority(
        string databasePath,
        string dataRoot,
        string protectedLegacyDataRoot,
        string protectedV25RuntimeRoot)
    {
        if (!AppPaths.IsWithinRoot(databasePath, dataRoot))
            throw new InvalidDataException("The V30 database is outside its selected data authority.");
        AppPaths.AssertNoReparseAncestors(databasePath);
        var markerPath = Path.Combine(dataRoot, AppPaths.V30CutoverMarkerName);
        AppPaths.AssertNoReparseAncestors(markerPath);
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadOnly,
            Pooling = false
        }.ToString();

        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using (var authority = connection.CreateCommand())
        {
            authority.CommandText = "SELECT authority_id FROM app_storage_authority;";
            using var reader = authority.ExecuteReader();
            if (!reader.Read() || !Guid.TryParse(reader.GetString(0), out var databaseAuthorityId) || reader.Read())
                throw new InvalidDataException("The V30 database does not contain exactly one storage authority record.");
            var marker = JsonSerializer.Deserialize<V30DataRootMarker>(File.ReadAllText(Path.Combine(dataRoot, AppPaths.V30CutoverMarkerName)), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidDataException("V30 cutover marker is invalid.");
            if (!Guid.TryParse(marker.AuthorityId, out var markerAuthorityId) || markerAuthorityId != databaseAuthorityId)
                throw new InvalidDataException("The V30 database and cutover marker identify different data authorities.");
        }

        using var meetings = connection.CreateCommand();
        meetings.CommandText = "SELECT folder_path, recording_path, audio_path, transcript_path, srt_path FROM meetings;";
        using var paths = meetings.ExecuteReader();
        while (paths.Read())
        {
            ValidatePersistedPath(paths.GetString(0), dataRoot, protectedLegacyDataRoot, protectedV25RuntimeRoot, required: true);
            ValidatePersistedPath(paths.IsDBNull(1) ? "" : paths.GetString(1), dataRoot, protectedLegacyDataRoot, protectedV25RuntimeRoot, required: false, allowExternalSource: true);
            for (var index = 2; index < 5; index++)
                ValidatePersistedPath(paths.IsDBNull(index) ? "" : paths.GetString(index), dataRoot, protectedLegacyDataRoot, protectedV25RuntimeRoot, required: false);
        }
    }

    internal static void ValidatePersistedPath(
        string value,
        string dataRoot,
        string protectedLegacyDataRoot,
        string protectedV25RuntimeRoot,
        bool required,
        bool allowExternalSource = false)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            if (required) throw new InvalidDataException("A V30 meeting folder path is empty.");
            return;
        }

        string fullPath;
        try
        {
            fullPath = Path.IsPathFullyQualified(value) ? Path.GetFullPath(value) : Path.GetFullPath(value, dataRoot);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            throw new InvalidDataException("A V30 meeting contains an invalid persisted path.", ex);
        }

        if (!allowExternalSource && !AppPaths.IsWithinRoot(fullPath, dataRoot))
            throw new InvalidDataException("A V30 meeting contains a persisted path outside its data authority.");
        RejectLegacyPath(fullPath, protectedLegacyDataRoot, "meeting path");
        RejectLegacyPath(fullPath, protectedV25RuntimeRoot, "meeting path");
        if (!allowExternalSource)
            AppPaths.AssertNoReparseAncestors(fullPath);
    }

    internal static void ValidateMeetingPaths(MeetingRecord meeting)
    {
        var legacyDataRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Archestro Meeting Vault");
        var legacyV25Runtime = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Archestro", "Meeting Vault");
        ValidatePersistedPath(meeting.FolderPath, AppPaths.Root, legacyDataRoot, legacyV25Runtime, required: true);
        ValidatePersistedPath(meeting.RecordingPath, AppPaths.Root, legacyDataRoot, legacyV25Runtime, required: false, allowExternalSource: true);
        ValidatePersistedPath(meeting.AudioPath, AppPaths.Root, legacyDataRoot, legacyV25Runtime, required: false);
        ValidatePersistedPath(meeting.TranscriptPath, AppPaths.Root, legacyDataRoot, legacyV25Runtime, required: false);
        ValidatePersistedPath(meeting.SrtPath, AppPaths.Root, legacyDataRoot, legacyV25Runtime, required: false);
    }

    private static void RejectLegacyPath(string? value, string protectedRoot, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value)) return;
        string fullPath;
        try { fullPath = Path.GetFullPath(value); }
        catch { throw new InvalidDataException($"A persisted {fieldName} is not a valid path."); }
        if (AppPaths.IsWithinRoot(fullPath, protectedRoot))
            throw new InvalidDataException($"A persisted {fieldName} still points to a protected legacy C-drive location.");
    }

    private static void ValidateSettingPath(string? value, string legacyDataRoot, string legacyRuntimeRoot, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value)) return;
        if (!Path.IsPathFullyQualified(value))
            throw new InvalidDataException($"A persisted {fieldName} must be absolute before V30 production startup.");
        RejectLegacyPath(value, legacyDataRoot, fieldName);
        RejectLegacyPath(value, legacyRuntimeRoot, fieldName);
    }

    internal sealed class V30DataRootMarker
    {
        public int SchemaVersion { get; set; }
        public string Product { get; set; } = "";
        public string CustomerVersion { get; set; } = "";
        public string InternalBuild { get; set; } = "";
        public string DataRoot { get; set; } = "";
        public string DatabaseRelativePath { get; set; } = "";
        public string SettingsRelativePath { get; set; } = "";
        public string AuthorityId { get; set; } = "";
    }
}
