using System.Reflection;
using System.Text.Json;
using Archestro.MeetingVault.Models;

namespace Archestro.MeetingVault.Services;

public static class AppPaths
{
    public const string V30ProductionRoot = @"D:\ARCHESTRO_DATA\MEETING_VAULT";
    public const string V30DataRootEnvironmentVariable = "ARCHESTRO_V30_DATA_ROOT";
    public const string QaDataRootEnvironmentVariable = "ARCHESTRO_QA_DATA_ROOT";
    public const string V30CutoverMarkerName = "ARCHSTRO_V30_DATA_ROOT.json";
    private const string V30DatabaseRelativePath = @"System\meeting-vault.db";
    private const string V30SettingsRelativePath = @"System\settings.json";

    private static string? _root;
    private static bool _qaMode;
    private static bool _productionV30;

    public static string Root => _root ?? throw new InvalidOperationException("AppPaths.Initialize must run before path access.");
    public static string Meetings => Path.Combine(Root, "Meetings");
    public static string Inbox => Path.Combine(Root, "Inbox");
    public static string System => Path.Combine(Root, "System");
    public static string Logs => Path.Combine(Root, "Logs");
    public static string Database => Path.Combine(System, "meeting-vault.db");
    public static string Settings => Path.Combine(System, "settings.json");
    public static string SpeakerModels => Path.Combine(System, "SpeakerModels");
    public static string SpeakerProfilePhotos => Path.Combine(System, "PeoplePhotos");
    public static string SpeakerVoiceSamples => Path.Combine(System, "PeopleVoiceSamples");
    public static string SpeakerProfiles => Path.Combine(System, "speaker-profiles.json");
    public static string Intelligence => Path.Combine(System, "Intelligence");
    public static string AiRuntime => Path.Combine(System, "AI", "llama");
    public static string AiModels => Path.Combine(System, "AI", "Models");
    public static bool IsV30Production => _productionV30 && !_qaMode;
    public static bool IsQaMode => _qaMode;

    public static void Initialize(IReadOnlyCollection<string> arguments)
    {
        var internalBuild = GetInternalBuild();
        _qaMode = IsExplicitQaInvocation(arguments);
        _productionV30 = internalBuild.Equals("V30", StringComparison.OrdinalIgnoreCase);
        _root = ResolveRoot(
            internalBuild,
            Environment.GetEnvironmentVariable(QaDataRootEnvironmentVariable),
            Environment.GetEnvironmentVariable(V30DataRootEnvironmentVariable),
            _qaMode,
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            V30ProductionRoot);

        if (IsV30Production)
            ValidatePreparedV30Root(_root, V30ProductionRoot);
        else if (_qaMode)
            AssertNoReparseAncestors(_root);
    }

    internal static string ResolveRoot(
        string internalBuild,
        string? qaRoot,
        string? v30Root,
        bool qaMode,
        string documentsPath,
        string approvedProductionRoot)
    {
        if (qaMode)
        {
            if (string.IsNullOrWhiteSpace(qaRoot))
                throw new InvalidOperationException("An explicit QA invocation requires ARCHESTRO_QA_DATA_ROOT.");
            var resolvedQa = ResolveAbsoluteCanonicalPath(qaRoot, "ARCHESTRO_QA_DATA_ROOT");
            if (IsSameOrNested(resolvedQa, approvedProductionRoot) || IsSameOrNested(approvedProductionRoot, resolvedQa))
                throw new InvalidOperationException("The QA data root must be disjoint from the V30 production data root.");
            return resolvedQa;
        }

        if (!internalBuild.Equals("V30", StringComparison.OrdinalIgnoreCase))
            return Path.Combine(documentsPath, "Archestro Meeting Vault");

        if (string.IsNullOrWhiteSpace(v30Root))
            throw new InvalidOperationException("V30 production data root is not configured; startup is blocked before any data access.");
        var resolvedProduction = ResolveAbsoluteCanonicalPath(v30Root, V30DataRootEnvironmentVariable);
        if (!PathsEqual(resolvedProduction, approvedProductionRoot))
            throw new InvalidOperationException("V30 production data root does not match the approved D-drive location.");
        return resolvedProduction;
    }

    internal static void ValidatePreparedV30Root(string root, string approvedProductionRoot)
    {
        var canonicalRoot = ResolveAbsoluteCanonicalPath(root, V30DataRootEnvironmentVariable);
        if (!PathsEqual(canonicalRoot, approvedProductionRoot))
            throw new InvalidOperationException("V30 production data root does not match the approved location.");
        var driveRoot = Path.GetPathRoot(canonicalRoot);
        if (string.IsNullOrWhiteSpace(driveRoot) || new DriveInfo(driveRoot).DriveType != DriveType.Fixed)
            throw new InvalidOperationException("V30 production data root must be on a fixed local volume.");

        RequireDirectory(canonicalRoot);
        var requiredDirectories = new[]
        {
            "Meetings", "Inbox", "System", "Logs", @"System\SpeakerModels", @"System\PeoplePhotos",
            @"System\PeopleVoiceSamples", @"System\Intelligence", @"System\AI", @"System\AI\llama", @"System\AI\Models"
        };
        AssertNoReparseAncestors(canonicalRoot);
        foreach (var relative in requiredDirectories)
            RequireDirectory(Path.Combine(canonicalRoot, relative));

        var markerPath = Path.Combine(canonicalRoot, V30CutoverMarkerName);
        RequireRegularFile(markerPath);
        var marker = JsonSerializer.Deserialize<V30DataRootAuthorityService.V30DataRootMarker>(File.ReadAllText(markerPath), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("V30 cutover marker is invalid.");
        if (marker.SchemaVersion != 1 ||
            !marker.Product.Equals("Archestro Meeting Vault", StringComparison.Ordinal) ||
            !marker.CustomerVersion.Equals("1.2.0", StringComparison.Ordinal) ||
            !marker.InternalBuild.Equals("V30", StringComparison.OrdinalIgnoreCase) ||
            !PathsEqual(marker.DataRoot, canonicalRoot) ||
            !marker.DatabaseRelativePath.Equals(V30DatabaseRelativePath, StringComparison.OrdinalIgnoreCase) ||
            !marker.SettingsRelativePath.Equals(V30SettingsRelativePath, StringComparison.OrdinalIgnoreCase) ||
            !Guid.TryParse(marker.AuthorityId, out _))
            throw new InvalidDataException("V30 cutover marker does not identify the approved product, build, paths, and authority.");

        RequireRegularFile(Path.Combine(canonicalRoot, V30DatabaseRelativePath));
        RequireRegularFile(Path.Combine(canonicalRoot, V30SettingsRelativePath));
        RequireNoReparseIfPresent(Path.Combine(canonicalRoot, V30DatabaseRelativePath + "-wal"));
        RequireNoReparseIfPresent(Path.Combine(canonicalRoot, V30DatabaseRelativePath + "-shm"));
    }

    public static void Ensure()
    {
        if (IsV30Production)
        {
            ValidatePreparedV30Root(Root, V30ProductionRoot);
            return; // Never create a missing production tree, DB, settings file, or marker.
        }

        if (_qaMode)
        {
            AssertNoReparseAncestors(Root);
            Directory.CreateDirectory(Root);
            AssertNoReparseAncestors(Root);
        }
        Directory.CreateDirectory(Meetings);
        Directory.CreateDirectory(Inbox);
        Directory.CreateDirectory(System);
        Directory.CreateDirectory(Logs);
        Directory.CreateDirectory(SpeakerModels);
        Directory.CreateDirectory(SpeakerProfilePhotos);
        Directory.CreateDirectory(SpeakerVoiceSamples);
        Directory.CreateDirectory(Intelligence);
        Directory.CreateDirectory(AiRuntime);
        Directory.CreateDirectory(AiModels);
    }

    public static string CreateMeetingFolder(string? requestedName, DateTimeOffset start)
    {
        var safe = Sanitize(string.IsNullOrWhiteSpace(requestedName) ? "Meeting" : requestedName!);
        var year = start.ToString("yyyy");
        var month = start.ToString("MM - MMMM", global::System.Globalization.CultureInfo.InvariantCulture);
        var day = start.ToString("yyyy-MM-dd");
        var parent = Path.Combine(Meetings, year, month, day);
        if (IsV30Production) AssertNoReparseAncestors(parent);
        Directory.CreateDirectory(parent);
        if (IsV30Production) AssertNoReparseAncestors(parent);

        var baseName = $"{start:HH-mm}__{safe}";
        var candidate = Path.Combine(parent, baseName);
        var counter = 2;
        while (Directory.Exists(candidate))
            candidate = Path.Combine(parent, $"{baseName}__{counter++}");

        Directory.CreateDirectory(candidate);
        if (IsV30Production) AssertNoReparseAncestors(candidate);
        return candidate;
    }

    public static string Sanitize(string input)
    {
        var result = input;
        foreach (var c in Path.GetInvalidFileNameChars())
            result = result.Replace(c.ToString(), "");
        result = string.Join("-", result.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        if (result.Length > 72) result = result[..72];
        return string.IsNullOrWhiteSpace(result) ? "Meeting" : result;
    }

    internal static string GetInternalBuild() =>
        Assembly.GetExecutingAssembly().GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(item => item.Key.Equals("InternalBuild", StringComparison.OrdinalIgnoreCase))?.Value ?? "";

    internal static bool IsExplicitQaInvocation(IEnumerable<string> arguments) => arguments.Any(argument =>
        argument.Equals("--v30-qa", StringComparison.OrdinalIgnoreCase) ||
        argument.Equals("--data-root-contract-self-test", StringComparison.OrdinalIgnoreCase) ||
        argument.Equals("--cloud-provider-qa", StringComparison.OrdinalIgnoreCase) ||
        argument.Equals("--self-test", StringComparison.OrdinalIgnoreCase) ||
        argument.EndsWith("-self-test", StringComparison.OrdinalIgnoreCase) ||
        argument.EndsWith("-qa", StringComparison.OrdinalIgnoreCase) ||
        argument.EndsWith("-matrix", StringComparison.OrdinalIgnoreCase));

    internal static bool IsWithinRoot(string candidatePath, string rootPath)
    {
        var root = NormalizePath(rootPath);
        var candidate = Path.IsPathFullyQualified(candidatePath)
            ? NormalizePath(candidatePath)
            : NormalizePath(Path.GetFullPath(candidatePath, root));
        return candidate.Equals(root, StringComparison.OrdinalIgnoreCase) ||
               candidate.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);
    }

    internal static bool PathsEqual(string first, string second) =>
        NormalizePath(first).Equals(NormalizePath(second), StringComparison.OrdinalIgnoreCase);

    internal static void AssertNoReparseAncestors(string path)
    {
        var fullPath = Path.GetFullPath(path);
        var drive = Path.GetPathRoot(fullPath) ?? throw new InvalidDataException("Path has no volume root.");
        var current = drive;
        foreach (var segment in fullPath[drive.Length..].Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                     .Where(segment => !string.IsNullOrWhiteSpace(segment)))
        {
            current = Path.Combine(current, segment);
            RequireNoReparseIfPresent(current);
        }
    }

    internal static string ResolveAbsoluteCanonicalPath(string path, string name)
    {
        if (!Path.IsPathFullyQualified(path))
            throw new InvalidOperationException($"{name} must be an absolute path.");
        var full = NormalizePath(Path.GetFullPath(path));
        var supplied = path.Replace(Path.AltDirectorySeparatorChar, Path.DirectorySeparatorChar)
            .TrimEnd(Path.DirectorySeparatorChar);
        if (!full.Equals(supplied, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"{name} must be canonical and must not contain relative path segments.");
        return full;
    }

    private static string NormalizePath(string path) =>
        Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private static bool IsSameOrNested(string candidate, string parent) =>
        PathsEqual(candidate, parent) || IsWithinRoot(candidate, parent);

    private static void RequireDirectory(string path)
    {
        if (!Directory.Exists(path))
            throw new DirectoryNotFoundException("A required V30 production data directory is missing.");
        var attributes = File.GetAttributes(path);
        if ((attributes & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("V30 production data paths cannot contain reparse points.");
    }

    private static void RequireRegularFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("A required V30 production data file is missing.");
        var attributes = File.GetAttributes(path);
        if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
            throw new InvalidDataException("V30 production data files cannot be directories or reparse points.");
    }

    private static void RequireNoReparseIfPresent(string path)
    {
        try
        {
            var attributes = File.GetAttributes(path);
            if ((attributes & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("V30 production data paths cannot contain reparse points.");
        }
        catch (FileNotFoundException) { }
        catch (DirectoryNotFoundException) { }
    }

}
