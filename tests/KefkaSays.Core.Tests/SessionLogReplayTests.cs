using System.Text.Json;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class SessionLogReplayTests
{
    [Fact]
    public async Task SessionWriterCreatesExpectedFilesAndRequiredFields()
    {
        var configPath = FindRepoFile("Config", "timeline.jsonc");
        var sessionsRoot = CreateTestSessionsRoot();
        await using var writer = await SessionLogWriter.CreateAsync(sessionsRoot, configPath);
        var accepted = new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Keyboard, TimeSpan.FromSeconds(15));

        await writer.WriteAcceptedInputAsync(accepted, ClockState.Running);
        await writer.WriteSessionEndedAsync(TimeSpan.FromSeconds(15), ClockState.Running);

        Assert.True(File.Exists(Path.Combine(writer.SessionDirectory, "session.jsonl")));
        Assert.True(File.Exists(Path.Combine(writer.SessionDirectory, "config.snapshot.jsonc")));
        Assert.True(Directory.Exists(Path.Combine(writer.SessionDirectory, "Screenshots")));

        var lines = await ReadAllLinesSharedAsync(writer.SessionLogPath);
        Assert.All(lines, line =>
        {
            using var document = JsonDocument.Parse(line);
            var root = document.RootElement;
            Assert.True(root.TryGetProperty("sequence", out _));
            Assert.True(root.TryGetProperty("eventType", out _));
            Assert.True(root.TryGetProperty("utcTime", out _));
            Assert.True(root.TryGetProperty("monotonicMs", out _));
            Assert.True(root.TryGetProperty("timelineMs", out _));
            Assert.True(root.TryGetProperty("clockState", out _));
            Assert.True(root.TryGetProperty("payload", out _));
        });
    }

    [Fact]
    public async Task ReplayReconstructsAcceptedInputsAndOutputsFromSnapshot()
    {
        var configPath = FindRepoFile("Config", "timeline.jsonc");
        var sessionsRoot = CreateTestSessionsRoot();
        string sessionDirectory;
        await using (var writer = await SessionLogWriter.CreateAsync(sessionsRoot, configPath))
        {
            sessionDirectory = writer.SessionDirectory;
            await writer.WriteAcceptedInputAsync(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Keyboard, TimeSpan.Zero), ClockState.Running);
            await writer.WriteAcceptedInputAsync(new AcceptedInput("chaos1-duration", "short", InputSide.Left, InputSource.Mouse, TimeSpan.Zero), ClockState.Running);
            await writer.WriteAcceptedInputAsync(new AcceptedInput("chaos2-truth", "false", InputSide.Right, InputSource.Mouse, TimeSpan.Zero), ClockState.Running);
            await writer.WriteSessionEndedAsync(TimeSpan.FromSeconds(90), ClockState.Running);
        }

        var replay = await new SessionReplayService().ReplayAsync(sessionDirectory);

        Assert.Equal("true", replay.FinalState.Inputs["chaos1-truth"].Value);
        Assert.Equal(["压缩水 / 叉形闪电 / 加速度炸弹", "雷出 · 闲静", "眼静"], replay.Outputs["output-0109"]);
    }

    [Fact]
    public async Task ReplayUsesConfigSnapshotAfterCurrentConfigChanges()
    {
        var configPath = FindRepoFile("Config", "timeline.jsonc");
        var sessionsRoot = CreateTestSessionsRoot();
        string sessionDirectory;
        await using (var writer = await SessionLogWriter.CreateAsync(sessionsRoot, configPath))
        {
            sessionDirectory = writer.SessionDirectory;
            await writer.WriteAcceptedInputAsync(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Keyboard, TimeSpan.Zero), ClockState.Running);
        }

        var snapshot = Path.Combine(sessionDirectory, "config.snapshot.jsonc");
        var snapshotText = await File.ReadAllTextAsync(snapshot);
        await File.WriteAllTextAsync(snapshot, snapshotText.Replace("凯夫卡时间轴", "Snapshot Timeline"));

        var replay = await new SessionReplayService().ReplayAsync(sessionDirectory);

        Assert.Equal("Snapshot Timeline", replay.Config.Name);
    }

    private static string CreateTestSessionsRoot()
    {
        var root = Path.Combine(FindRepoDirectory(), "Logs", "TestSessions", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static async Task<string[]> ReadAllLinesSharedAsync(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        var text = await reader.ReadToEndAsync();
        return text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }

    private static string FindRepoFile(params string[] pathParts)
    {
        var candidate = Path.Combine(new[] { FindRepoDirectory() }.Concat(pathParts).ToArray());
        if (!File.Exists(candidate))
        {
            throw new FileNotFoundException($"Could not find {candidate}.");
        }

        return candidate;
    }

    private static string FindRepoDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "KefkaSays.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException($"Could not find repo from {AppContext.BaseDirectory}.");
    }
}
