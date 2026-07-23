using KefkaSays.Core.Models;

namespace KefkaSays.App.Services;

public static class OutputTextFormatter
{
    public static string Format(OutputDisplayState output) =>
        Format(output, includeDiagnostics: true);

    public static string FormatNormalLines(OutputDisplayState output) =>
        Format(output, includeDiagnostics: false);

    private static string Format(OutputDisplayState output, bool includeDiagnostics) =>
        string.Join(
            ", ",
            output.LineItems
                .Where(line => includeDiagnostics || line.Kind == OutputLineKind.Normal)
                .Select(line => line.Text)
                .Where(line => !string.IsNullOrWhiteSpace(line)));
}
