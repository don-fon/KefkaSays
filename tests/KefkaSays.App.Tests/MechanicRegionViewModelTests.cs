using System.IO;
using KefkaSays.App.Services;
using KefkaSays.App.ViewModels;
using KefkaSays.Core.Models;
using KefkaSays.Core.Services;

namespace KefkaSays.App.Tests;

public sealed class MechanicRegionViewModelTests
{
    [Fact]
    public async Task OnlyActiveRegionCanSubmitCurrentInput()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);
            var exdeath = new MechanicRegionViewModel(config, "exdeath", service);

            Assert.True(chaos.HasActiveInput);
            Assert.False(exdeath.HasActiveInput);
            Assert.True(chaos.SubmitLeftCommand.CanExecute(null));
            Assert.False(exdeath.SubmitLeftCommand.CanExecute(null));
        }
    }

    [Fact]
    public async Task MouseCommandRecordsInputThroughSharedSubmissionService()
    {
        var (config, service, writer) = await CreateServicesAsync();
        await using (writer)
        {
            var chaos = new MechanicRegionViewModel(config, "chaos", service);

            await chaos.SubmitLeftCommand.ExecuteAsync(null);

            Assert.Equal("true", service.State.Inputs["chaos1-truth"].Value);
            Assert.Contains("chaos1-truth", chaos.LastResultText);
        }
    }

    private static async Task<(TimelineConfig Config, InputSubmissionService Service, SessionLogWriter Writer)> CreateServicesAsync()
    {
        var configPath = FindRepoFile("Config", "timeline.jsonc");
        var config = await new TimelineConfigLoader().LoadAsync(configPath);
        var manualClock = new ManualMonotonicClock();
        var clock = new FightClock(manualClock, TimelineTime.Parse(config.Clock.InitialTime), config.Sync.CorrectionSpeedPerSecond);
        var coordinator = new InputCoordinator(config, clock, new TimelineSynchronizer(config));
        var writer = await SessionLogWriter.CreateAsync(CreateTestSessionsRoot(), configPath);
        return (config, new InputSubmissionService(coordinator, clock, writer), writer);
    }

    private static string CreateTestSessionsRoot()
    {
        var root = Path.Combine(FindRepoDirectory(), "Logs", "TestSessions", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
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
