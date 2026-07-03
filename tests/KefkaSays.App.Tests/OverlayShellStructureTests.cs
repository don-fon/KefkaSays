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

    [Fact]
    public void OverlayShellRegionsAreContiguousTwoByTwoGrid()
    {
        var repo = FindRepoDirectory();
        var shellXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "OverlayShellWindow.xaml"));

        Assert.Equal(2, CountOccurrences(shellXaml, "<RowDefinition Height=\"*\""));
        Assert.Equal(2, CountOccurrences(shellXaml, "<ColumnDefinition Width=\"*\""));
        Assert.DoesNotContain("Grid.Row=\"2\"", shellXaml);
        Assert.DoesNotContain("Grid.Column=\"2\"", shellXaml);
        Assert.DoesNotContain("Margin=\"12\"", shellXaml);
        Assert.DoesNotContain("<RowDefinition Height=\"Auto\"", shellXaml);
        Assert.DoesNotContain("<ColumnDefinition Width=\"Auto\"", shellXaml);
        Assert.Contains("x:Name=\"ExdeathHost\" Grid.Row=\"0\" Grid.Column=\"0\"", shellXaml);
        Assert.Contains("x:Name=\"ChaosHost\" Grid.Row=\"0\" Grid.Column=\"1\"", shellXaml);
        Assert.Contains("x:Name=\"KefkaHost\" Grid.Row=\"1\" Grid.Column=\"0\"", shellXaml);
        Assert.Contains("x:Name=\"OutputHost\" Grid.Row=\"1\" Grid.Column=\"1\"", shellXaml);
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

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }
}
