using System.Text.Json;

namespace Archestro.MeetingVault.Services;

/// <summary>Builds safe local CLI arguments for the pinned Whisper.cpp runtime.</summary>
public static class NativeWhisperCliService
{
    public const string ModelFileName = "ggml-large-v3-turbo-q5_0.bin";

    public static bool IsWhisperCli(string? path) =>
        !string.IsNullOrWhiteSpace(path) &&
        Path.GetFileName(path).Equals("whisper-cli.exe", StringComparison.OrdinalIgnoreCase);

    public static string GetModelPath(string runtimeRoot) => Path.Combine(runtimeRoot, "models", ModelFileName);

    public static List<string> BuildArguments(
        string runtimeRoot,
        string audioPath,
        string outputPrefix,
        string? language,
        string? prompt,
        int threads,
        bool writeText,
        bool writeSrt)
    {
        if (!Path.IsPathFullyQualified(audioPath) || !Path.IsPathFullyQualified(outputPrefix))
            throw new ArgumentException("Whisper input and output paths must be absolute.");
        if (!writeText && !writeSrt)
            throw new ArgumentException("At least one transcript output format must be selected.");

        var args = new List<string>
        {
            "-m", GetModelPath(runtimeRoot),
            "-f", Path.GetFullPath(audioPath),
            "-t", Math.Clamp(threads, 1, 8).ToString(),
            "--no-prints"
        };
        if (writeText) args.Add("-otxt");
        if (writeSrt) args.Add("-osrt");
        args.Add("-of"); args.Add(Path.GetFullPath(outputPrefix));
        if (!string.IsNullOrWhiteSpace(language))
        {
            args.Add("--language"); args.Add(language.Trim());
        }
        if (!string.IsNullOrWhiteSpace(prompt))
        {
            args.Add("--prompt"); args.Add(prompt);
        }
        return args;
    }

    /// <summary>Runs a no-egress integration check against only synthetic audio under the active QA root.</summary>
    public static async Task RunSyntheticSelfTestAsync()
    {
        var receiptPath = Environment.GetEnvironmentVariable("ARCHESTRO_NATIVE_WHISPER_QA_OUTPUT");
        var audioPath = Environment.GetEnvironmentVariable("ARCHESTRO_NATIVE_WHISPER_QA_AUDIO");
        var executable = Environment.GetEnvironmentVariable("ARCHESTRO_NATIVE_WHISPER_CLI");
        RequireWithinQa(receiptPath, "ARCHESTRO_NATIVE_WHISPER_QA_OUTPUT");
        RequireWithinQa(audioPath, "ARCHESTRO_NATIVE_WHISPER_QA_AUDIO");
        RequireWithinQa(executable, "ARCHESTRO_NATIVE_WHISPER_CLI");
        if (!File.Exists(audioPath)) throw new FileNotFoundException("Synthetic local Whisper audio is missing.", audioPath);
        if (!IsWhisperCli(executable) || !File.Exists(executable)) throw new FileNotFoundException("The official Whisper CLI is missing.", executable);

        var runtimeRoot = SystemQaService.ResolveNativeRuntimeRoot(executable!);
        if (!AppPaths.IsWithinRoot(runtimeRoot, AppPaths.Root))
            throw new InvalidDataException("The synthetic Whisper runtime must be inside the task-owned QA root.");
        var legacyBridge = Path.Combine(AppPaths.Root, "fixtures", "legacy-c", "ArchestroTranscriptionBridge.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(legacyBridge)!);
        await File.WriteAllTextAsync(legacyBridge, "synthetic legacy bridge path fixture");
        var productionSelection = SettingsService.SelectNativeRuntime(legacyBridge, executable!, runtimeRoot, v30Production: true);
        var v25Selection = SettingsService.SelectNativeRuntime(legacyBridge, executable!, runtimeRoot, v30Production: false);
        if (!string.Equals(productionSelection, executable, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(v25Selection, legacyBridge, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("V30 packaged-runtime isolation or V25 configured-runtime preservation failed.");
        var outputDirectory = Path.Combine(AppPaths.Root, "native-whisper-cli-synthetic-output");
        Directory.CreateDirectory(outputDirectory);
        var outputPrefix = Path.Combine(outputDirectory, "synthetic-en");
        var args = BuildArguments(runtimeRoot, audioPath!, outputPrefix, "en", null, 4, writeText: true, writeSrt: true);
        var builderProbe = BuildArguments(runtimeRoot, audioPath!, outputPrefix, "en", "synthetic context", 99, writeText: true, writeSrt: true);
        var threadIndex = builderProbe.FindIndex(argument => argument.Equals("-t", StringComparison.Ordinal));
        if (!IsWhisperCli(executable) || !args.SequenceEqual(new[]
            {
                "-m", GetModelPath(runtimeRoot), "-f", Path.GetFullPath(audioPath!), "-t", "4", "--no-prints",
                "-otxt", "-osrt", "-of", Path.GetFullPath(outputPrefix), "--language", "en"
            }, StringComparer.Ordinal) ||
            threadIndex < 0 || threadIndex + 1 >= builderProbe.Count || builderProbe[threadIndex + 1] != "8" ||
            !builderProbe.Contains("synthetic context"))
            throw new InvalidDataException("The product Whisper CLI argument contract failed.");
        var engineDirectory = Path.GetDirectoryName(executable!)!;
        var logPath = Path.Combine(outputDirectory, "native-whisper-cli.log");
        var result = await ProcessService.RunDetailedAsync(executable!, args, logPath, engineDirectory, CancellationToken.None);
        var txtPath = outputPrefix + ".txt";
        var srtPath = outputPrefix + ".srt";
        if (result.ExitCode != 0) throw new InvalidOperationException($"Whisper CLI returned exit code {result.ExitCode}.");
        if (!string.IsNullOrWhiteSpace(result.StandardOutput)) throw new InvalidDataException("Whisper transcript text escaped to captured stdout.");
        if (LeaksSyntheticTranscript(result.StandardError))
            throw new InvalidDataException("Synthetic transcript text escaped to captured stderr.");
        if (!File.Exists(txtPath) || !File.Exists(srtPath)) throw new InvalidDataException("Whisper did not produce both requested transcript formats.");
        var transcript = await File.ReadAllTextAsync(txtPath);
        if (!transcript.Contains("Archestro", StringComparison.OrdinalIgnoreCase) ||
            !transcript.Contains("offline transcription test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Whisper output did not match the synthetic speech fixture.");
        var processLog = await File.ReadAllTextAsync(logPath);
        if (LeaksSyntheticTranscript(processLog))
            throw new InvalidDataException("Synthetic transcript text escaped into the process log.");

        var receipt = new
        {
            status = "PASS",
            testLayer = "SYNTHETIC_NO_EGRESS_NATIVE_WHISPER_INTEGRATION",
            runtimeVersion = "whisper.cpp v1.9.2 win-x64",
            model = ModelFileName,
            inputBytes = new FileInfo(audioPath!).Length,
            outputBytes = new { txt = new FileInfo(txtPath).Length, srt = new FileInfo(srtPath).Length },
            stdoutTranscriptSuppressed = result.StandardOutput.Length == 0,
            transcriptTextExcludedFromCapturedStderrAndProcessLog = true,
            checks = new[]
            {
                "PASS: product CLI identity and runtime root resolver",
                "PASS: V30 selects packaged D runtime over an existing C bridge; V25 keeps its configured bridge",
                "PASS: product argument builder uses pinned model, absolute paths, CPU limit, TXT/SRT, language/prompt and no-print mode",
                "PASS: official local engine transcribed the synthetic English phrase",
                "PASS: TXT and SRT files were produced under QA",
                "PASS: transcript text was excluded from stdout, stderr and process log"
            }
        };
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(receiptPath!))!);
        await File.WriteAllTextAsync(receiptPath!, JsonSerializer.Serialize(receipt, new JsonSerializerOptions { WriteIndented = true }));
    }

    private static void RequireWithinQa(string? path, string variableName)
    {
        if (string.IsNullOrWhiteSpace(path) || !AppPaths.IsWithinRoot(path, AppPaths.Root))
            throw new InvalidOperationException($"{variableName} must be within the task-owned QA root.");
    }

    private static bool LeaksSyntheticTranscript(string value) =>
        value.Contains("Hello Archestro", StringComparison.OrdinalIgnoreCase) ||
        value.Contains("offline transcription test", StringComparison.OrdinalIgnoreCase);
}
