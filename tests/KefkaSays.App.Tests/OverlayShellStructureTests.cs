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
        Assert.Contains("x:Name=\"MinimizeButton\"", shellXaml);
        Assert.Contains("Click=\"MinimizeButtonClick\"", shellXaml);
        Assert.Contains("Style=\"{StaticResource OverlayMinimizeButtonStyle}\"", shellXaml);
        Assert.Contains("x:Name=\"CloseButton\"", shellXaml);
        Assert.Contains("Click=\"CloseButtonClick\"", shellXaml);
        Assert.Contains("Style=\"{StaticResource OverlayCloseButtonStyle}\"", shellXaml);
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
        Assert.Contains("Panel.ZIndex=\"10\"", shellXaml);
        Assert.Contains("HorizontalAlignment=\"Right\"", shellXaml);
        Assert.Contains("VerticalAlignment=\"Top\"", shellXaml);
        Assert.Contains("Margin=\"0,2,22,0\"", shellXaml);
        Assert.Contains("Margin=\"0,2,2,0\"", shellXaml);
    }

    [Fact]
    public void OverlayShellWindowButtonsUseExpectedWindowActions()
    {
        var repo = FindRepoDirectory();
        var shellCode = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "OverlayShellWindow.xaml.cs"));
        var stylesXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Themes", "OverlayStyles.xaml"));

        Assert.Contains("private void CloseButtonClick(object sender, RoutedEventArgs e)", shellCode);
        Assert.Contains("Application.Current.Shutdown();", shellCode);
        Assert.Contains("private void MinimizeButtonClick(object sender, RoutedEventArgs e)", shellCode);
        Assert.Contains("WindowState = WindowState.Minimized;", shellCode);
        Assert.Contains("x:Key=\"OverlayCloseButtonStyle\"", stylesXaml);
        Assert.Contains("x:Key=\"OverlayMinimizeButtonStyle\"", stylesXaml);
        Assert.Equal(2, CountOccurrences(stylesXaml, "<Setter Property=\"Width\" Value=\"18\" />"));
        Assert.Equal(2, CountOccurrences(stylesXaml, "<Setter Property=\"Height\" Value=\"18\" />"));
    }

    [Fact]
    public void OverlayWindowShowsInTaskbarForMinimizedRestore()
    {
        var repo = FindRepoDirectory();
        var overlayCode = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "OverlayWindow.cs"));

        Assert.Contains("ShowInTaskbar = true;", overlayCode);
        Assert.DoesNotContain("ShowInTaskbar = false;", overlayCode);
    }

    [Fact]
    public void OverlayShellDefaultHeightSupportsTwoCardQuadrants()
    {
        var repo = FindRepoDirectory();
        var shellXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "OverlayShellWindow.xaml"));

        Assert.Contains("Height=\"560\"", shellXaml);
        Assert.Contains("MinHeight=\"560\"", shellXaml);
    }

    [Fact]
    public void MechanicRegionUsesCompactCardChrome()
    {
        var repo = FindRepoDirectory();
        var stylesXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Themes", "OverlayStyles.xaml"));
        var regionXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "MechanicRegionControl.xaml"));

        Assert.Contains("<Setter Property=\"FontSize\" Value=\"16\" />", stylesXaml);
        Assert.Contains("<Setter Property=\"Height\" Value=\"24\" />", stylesXaml);
        Assert.Contains("<Setter Property=\"Padding\" Value=\"7,5\" />", stylesXaml);
        Assert.Contains("<Setter Property=\"Margin\" Value=\"0,0,0,4\" />", stylesXaml);
        Assert.Contains("FontSize=\"14\"", regionXaml);
        Assert.Contains("Margin=\"0,4,0,5\"", regionXaml);
        Assert.Contains("Margin=\"0,0,0,3\"", regionXaml);
    }

    [Fact]
    public void OutputRegionRendersBuffIconsInlineWithText()
    {
        var repo = FindRepoDirectory();
        var outputXaml = File.ReadAllText(Path.Combine(repo, "src", "KefkaSays.App", "Views", "OutputRegionControl.xaml"));

        Assert.Contains("<Grid Margin=\"0,6,0,0\">", outputXaml);
        Assert.Contains("<ColumnDefinition Width=\"Auto\" />", outputXaml);
        Assert.Contains("<ColumnDefinition Width=\"*\" />", outputXaml);
        Assert.Contains("ItemsSource=\"{Binding Buffs}\"", outputXaml);
        Assert.Contains("Text=\"{Binding Text}\"", outputXaml);
        Assert.Contains("TextWrapping=\"Wrap\"", outputXaml);
        Assert.Contains("Binding=\"{Binding Buffs.Count}\" Value=\"0\"", outputXaml);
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
