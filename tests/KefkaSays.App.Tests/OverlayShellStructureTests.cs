using System.IO;

namespace KefkaSays.App.Tests;

public sealed class OverlayShellStructureTests
{
    [Fact]
    public void OverlayShellHostsFourRegionsInOneTopLevelWindow()
    {
        var repo = FindRepoDirectory();
        var shellXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "OverlayShellWindow.xaml"));
        var appStartup = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "App.xaml.cs"));

        Assert.Contains("x:Class=\"KefkaSays.App.Views.OverlayShellWindow\"", shellXaml);
        Assert.Contains("ExdeathHost", shellXaml);
        Assert.Contains("ChaosHost", shellXaml);
        Assert.Contains("KefkaHost", shellXaml);
        Assert.Contains("OutputHost", shellXaml);
        Assert.Contains("new OverlayShellWindow", appStartup);
        Assert.DoesNotContain("new ExdeathWindow", appStartup);
        Assert.DoesNotContain("new ChaosWindow", appStartup);
        Assert.DoesNotContain("new KefkaWindow", appStartup);
        Assert.DoesNotContain("new OutputWindow", appStartup);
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
