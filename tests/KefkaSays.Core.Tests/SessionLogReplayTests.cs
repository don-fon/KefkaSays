using System.Text.Json;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.Core.Tests;

public sealed class SessionLogReplayTests
{
    [Fact]
    public async Task SessionWriterCreatesExpectedFilesAndRequiredFields()
    {
        var sessionsRoot = CreateTestSessionsRoot();
        var configPath = await CreateTestConfigFileAsync(sessionsRoot);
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
        var sessionsRoot = CreateTestSessionsRoot();
        var configPath = await CreateTestConfigFileAsync(sessionsRoot);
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
        Assert.Equal(["Mechanic", "Truth true", "First true"], replay.Outputs["output-0109"]);
    }

    [Fact]
    public async Task ReplayUsesConfigSnapshotAfterCurrentConfigChanges()
    {
        var sessionsRoot = CreateTestSessionsRoot();
        var configPath = await CreateTestConfigFileAsync(sessionsRoot);
        string sessionDirectory;
        await using (var writer = await SessionLogWriter.CreateAsync(sessionsRoot, configPath))
        {
            sessionDirectory = writer.SessionDirectory;
            await writer.WriteAcceptedInputAsync(new AcceptedInput("chaos1-truth", "true", InputSide.Left, InputSource.Keyboard, TimeSpan.Zero), ClockState.Running);
        }

        var snapshot = Path.Combine(sessionDirectory, "config.snapshot.jsonc");
        var snapshotText = await File.ReadAllTextAsync(snapshot);
        await File.WriteAllTextAsync(snapshot, snapshotText.Replace("00:15.000", "00:12.000"));

        var replay = await new SessionReplayService().ReplayAsync(sessionDirectory);

        Assert.Equal("00:12.000", replay.Config.Clock.InitialTime);
    }

    [Fact]
    public async Task SessionEndedCanBeWaitedSynchronouslyOnSingleThreadedContext()
    {
        var sessionsRoot = CreateTestSessionsRoot();
        var configPath = await CreateTestConfigFileAsync(sessionsRoot);
        await using var writer = await SessionLogWriter.CreateAsync(sessionsRoot, configPath);
        using var completed = new ManualResetEventSlim();
        Exception? exception = null;

        var thread = new Thread(() =>
        {
            SynchronizationContext.SetSynchronizationContext(new SynchronizationContext());
            try
            {
                writer.WriteSessionEndedAsync(TimeSpan.FromSeconds(15), ClockState.Running)
                    .GetAwaiter()
                    .GetResult();
            }
            catch (Exception ex)
            {
                exception = ex;
            }
            finally
            {
                completed.Set();
            }
        })
        {
            IsBackground = true
        };

        thread.Start();

        Assert.True(completed.Wait(TimeSpan.FromSeconds(2)));
        Assert.Null(exception);
    }

    private static string CreateTestSessionsRoot()
    {
        var root = Path.Combine(FindRepoDirectory(), "Logs", "TestSessions", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static async Task<string> CreateTestConfigFileAsync(string sessionsRoot)
    {
        var configPath = Path.Combine(sessionsRoot, "timeline.jsonc");
        var json = JsonSerializer.Serialize(
            TestTimelineConfigFactory.CreateOutputConfig(),
            new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(configPath, json);
        return configPath;
    }

    private static async Task<string[]> ReadAllLinesSharedAsync(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        var text = await reader.ReadToEndAsync();
        return text.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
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
